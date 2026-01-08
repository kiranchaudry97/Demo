// SqliteFallbackQueueService is een duurzame fallback opslag met eenvoudige AES encryptie.
// Korte uitleg (NL):
// - Slaat foutieve orders, iDocs en SAP-statussen op in een SQLite database.
// - Payloads worden versleuteld met een AES sleutel (base64 in env var FALLBACK_ENCRYPTION_KEY).
using System;
using System.Data;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Demo.Web.Services;

public class SqliteFallbackQueueService : IDisposable
{
    private readonly string _dbPath;
    private readonly byte[] _key;
    private readonly ILogger<SqliteFallbackQueueService> _logger;

    public SqliteFallbackQueueService(IConfiguration config, ILogger<SqliteFallbackQueueService> logger)
    {
        _logger = logger;
        _dbPath = config.GetValue<string>("Fallback:SqlitePath") ?? Path.Combine(Path.GetTempPath(), "fallback.db");

        var keyBase64 = Environment.GetEnvironmentVariable("FALLBACK_ENCRYPTION_KEY");
        if (string.IsNullOrEmpty(keyBase64))
            throw new InvalidOperationException("Environment variable FALLBACK_ENCRYPTION_KEY must be set (base64 32 bytes)");

        _key = Convert.FromBase64String(keyBase64);

        Initialize();
    }

    public IReadOnlyList<(string MessageId, DateTime CreatedUtc)> GetPendingOrders()
    {
        var list = new System.Collections.Generic.List<(string, DateTime)>();
        using var conn = new SqliteConnection($"Data Source={_dbPath}");
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT MessageId, CreatedUtc FROM Orders ORDER BY CreatedUtc DESC";
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            var id = reader.GetString(0);
            var created = DateTime.Parse(reader.GetString(1));
            list.Add((id, created));
        }
        return list;
    }

    public bool TryGetOrderPayload(string messageId, out string json)
    {
        json = string.Empty;
        using var conn = new SqliteConnection($"Data Source={_dbPath}");
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Payload FROM Orders WHERE MessageId = $id";
        cmd.Parameters.AddWithValue("$id", messageId);
        var res = cmd.ExecuteScalar();
        if (res is byte[] data)
        {
            json = DecryptString(data);
            return true;
        }
        return false;
    }

    private void Initialize()
    {
        var dir = Path.GetDirectoryName(_dbPath);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        using var conn = new SqliteConnection($"Data Source={_dbPath}");
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
CREATE TABLE IF NOT EXISTS Orders (
  MessageId TEXT PRIMARY KEY,
  Payload BLOB,
  CreatedUtc TEXT
);
CREATE TABLE IF NOT EXISTS Idocs (
  Belnr TEXT PRIMARY KEY,
  Xml BLOB,
  CreatedUtc TEXT
);
CREATE TABLE IF NOT EXISTS SapStatuses (
  Belnr TEXT PRIMARY KEY,
  Status TEXT,
  UpdatedUtc TEXT
);
";
        cmd.ExecuteNonQuery();
    }

    public bool TryGetIdoc(string belnr, out string xml)
    {
        xml = string.Empty;
        using var conn = new SqliteConnection($"Data Source={_dbPath}");
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Xml FROM Idocs WHERE Belnr = $b";
        cmd.Parameters.AddWithValue("$b", belnr);
        var res = cmd.ExecuteScalar();
        if (res is byte[] data)
        {
            xml = DecryptString(data);
            return true;
        }
        return false;
    }

    public void EnqueueOrder(string messageId, string json)
    {
        var enc = EncryptString(json);
        using var conn = new SqliteConnection($"Data Source={_dbPath}");
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "INSERT OR REPLACE INTO Orders (MessageId, Payload, CreatedUtc) VALUES ($id, $payload, $now)";
        cmd.Parameters.AddWithValue("$id", messageId);
        cmd.Parameters.AddWithValue("$payload", enc);
        cmd.Parameters.AddWithValue("$now", DateTime.UtcNow.ToString("o"));
        cmd.ExecuteNonQuery();
    }

    public void SaveIdoc(string belnr, string xml)
    {
        var enc = EncryptString(xml);
        using var conn = new SqliteConnection($"Data Source={_dbPath}");
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "INSERT OR REPLACE INTO Idocs (Belnr, Xml, CreatedUtc) VALUES ($b, $xml, $now)";
        cmd.Parameters.AddWithValue("$b", belnr);
        cmd.Parameters.AddWithValue("$xml", enc);
        cmd.Parameters.AddWithValue("$now", DateTime.UtcNow.ToString("o"));
        cmd.ExecuteNonQuery();
    }

    public void SetSapStatus(string belnr, string status)
    {
        using var conn = new SqliteConnection($"Data Source={_dbPath}");
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "INSERT OR REPLACE INTO SapStatuses (Belnr, Status, UpdatedUtc) VALUES ($b, $s, $now)";
        cmd.Parameters.AddWithValue("$b", belnr);
        cmd.Parameters.AddWithValue("$s", status);
        cmd.Parameters.AddWithValue("$now", DateTime.UtcNow.ToString("o"));
        cmd.ExecuteNonQuery();
    }

    public bool TryGetSapStatus(string belnr, out string status)
    {
        status = string.Empty;
        using var conn = new SqliteConnection($"Data Source={_dbPath}");
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Status FROM SapStatuses WHERE Belnr = $b";
        cmd.Parameters.AddWithValue("$b", belnr);
        var res = cmd.ExecuteScalar();
        if (res != null)
        {
            status = res.ToString()!;
            return true;
        }

        return false;
    }

    private byte[] EncryptString(string plaintext)
    {
        using var aes = Aes.Create();
        aes.Key = _key;
        aes.GenerateIV();
        using var encryptor = aes.CreateEncryptor();
        var plain = Encoding.UTF8.GetBytes(plaintext);
        var cipher = encryptor.TransformFinalBlock(plain, 0, plain.Length);
        var result = new byte[aes.IV.Length + cipher.Length];
        Buffer.BlockCopy(aes.IV, 0, result, 0, aes.IV.Length);
        Buffer.BlockCopy(cipher, 0, result, aes.IV.Length, cipher.Length);
        return result;
    }

    private string DecryptString(byte[] data)
    {
        using var aes = Aes.Create();
        aes.Key = _key;
        var iv = new byte[aes.BlockSize / 8];
        Buffer.BlockCopy(data, 0, iv, 0, iv.Length);
        var cipher = new byte[data.Length - iv.Length];
        Buffer.BlockCopy(data, iv.Length, cipher, 0, cipher.Length);
        aes.IV = iv;
        using var decryptor = aes.CreateDecryptor();
        var plain = decryptor.TransformFinalBlock(cipher, 0, cipher.Length);
        return Encoding.UTF8.GetString(plain);
    }

    public void Dispose()
    {
        // nothing
    }

}
