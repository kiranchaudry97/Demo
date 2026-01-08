using Demo.Models;
using Demo.Maui.Services;
using Microsoft.Maui.Controls;
using System;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.ComponentModel;

namespace Demo.Maui.ViewModels;

public class OrderViewModel : INotifyPropertyChanged
{
    private readonly ApiService _api;

    public event PropertyChangedEventHandler PropertyChanged;

    string? _klantNaam;
    public string KlantNaam { get => _klantNaam ?? string.Empty; set { _klantNaam = value; NotifyChanged(nameof(KlantNaam)); Validate(); (PlaatsOrderCommand as Command)?.ChangeCanExecute(); } }

    string? _email;
    public string Email { get => _email ?? string.Empty; set { _email = value; NotifyChanged(nameof(Email)); Validate(); (PlaatsOrderCommand as Command)?.ChangeCanExecute(); } }

    string? _adres;
    public string Adres { get => _adres ?? string.Empty; set { _adres = value; NotifyChanged(nameof(Adres)); } }

    string? _boekTitel;
    public string BoekTitel { get => _boekTitel ?? string.Empty; set { _boekTitel = value; NotifyChanged(nameof(BoekTitel)); Validate(); (PlaatsOrderCommand as Command)?.ChangeCanExecute(); } }

    decimal _prijs;
    public decimal Prijs { get => _prijs; set { _prijs = value; NotifyChanged(nameof(Prijs)); Validate(); (PlaatsOrderCommand as Command)?.ChangeCanExecute(); } }

    int _aantal;
    public int Aantal { get => _aantal; set { _aantal = value; NotifyChanged(nameof(Aantal)); Validate(); (PlaatsOrderCommand as Command)?.ChangeCanExecute(); } }

    bool _isBusy;
    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            _isBusy = value;
            NotifyChanged(nameof(IsBusy));
            NotifyChanged(nameof(IsNotBusy));
            (PlaatsOrderCommand as Command)?.ChangeCanExecute();
        }
    }

    public bool IsNotBusy => !IsBusy;

    string? _salesforceId;
    public string SalesforceId { get => _salesforceId ?? string.Empty; set { _salesforceId = value; NotifyChanged(nameof(SalesforceId)); } }

    string? _sapStatus;
    public string SapStatus { get => _sapStatus ?? string.Empty; set { _sapStatus = value; NotifyChanged(nameof(SapStatus)); } }

    string? _errorMessage;
    public string ErrorMessage { get => _errorMessage ?? string.Empty; set { _errorMessage = value; NotifyChanged(nameof(ErrorMessage)); } }

    public ICommand PlaatsOrderCommand { get; }

    public OrderViewModel(ApiService api)
    {
        _api = api;
        PlaatsOrderCommand = new Command(async () => await PlaatsOrder(), () => IsNotBusy && IsValid);
        // initial validation
        Validate();
        LoadData();
    }

    private void NotifyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    private bool _isValid;
    public bool IsValid { get => _isValid; private set { _isValid = value; NotifyChanged(nameof(IsValid)); NotifyChanged(nameof(CanSubmit)); (PlaatsOrderCommand as Command)?.ChangeCanExecute(); } }

    public string KlantNaamError { get; private set; } = string.Empty;
    public string EmailError { get; private set; } = string.Empty;
    public string BoekTitelError { get; private set; } = string.Empty;
    public string PrijsError { get; private set; } = string.Empty;
    public string AantalError { get; private set; } = string.Empty;

    private bool _hasKlantNaamError;
    private bool _hasEmailError;
    private bool _hasBoekTitelError;
    private bool _hasPrijsError;
    private bool _hasAantalError;

    public bool HasKlantNaamError { get => _hasKlantNaamError; private set { _hasKlantNaamError = value; NotifyChanged(nameof(HasKlantNaamError)); } }
    public bool HasEmailError { get => _hasEmailError; private set { _hasEmailError = value; NotifyChanged(nameof(HasEmailError)); } }
    public bool HasBoekTitelError { get => _hasBoekTitelError; private set { _hasBoekTitelError = value; NotifyChanged(nameof(HasBoekTitelError)); } }
    public bool HasPrijsError { get => _hasPrijsError; private set { _hasPrijsError = value; NotifyChanged(nameof(HasPrijsError)); } }
    public bool HasAantalError { get => _hasAantalError; private set { _hasAantalError = value; NotifyChanged(nameof(HasAantalError)); } }

    public bool CanSubmit => IsNotBusy && IsValid;

    public System.Collections.ObjectModel.ObservableCollection<Demo.Models.Boek> Boeken { get; } = new System.Collections.ObjectModel.ObservableCollection<Demo.Models.Boek>();
    public System.Collections.ObjectModel.ObservableCollection<Demo.Models.Klant> Klanten { get; } = new System.Collections.ObjectModel.ObservableCollection<Demo.Models.Klant>();

    Demo.Models.Boek? _selectedBoek;
    public Demo.Models.Boek? SelectedBoek { get => _selectedBoek; set { _selectedBoek = value; NotifyChanged(nameof(SelectedBoek)); } }

    Demo.Models.Klant? _selectedKlant;
    public Demo.Models.Klant? SelectedKlant { get => _selectedKlant; set { _selectedKlant = value; NotifyChanged(nameof(SelectedKlant)); NotifyChanged(nameof(SelectedKlantNaam)); NotifyChanged(nameof(SelectedKlantEmail)); NotifyChanged(nameof(SelectedKlantAdres)); } }

    // Always show explicit EUR symbol
    // Prijsweergave met EUR-symbool; gebruikt 2 decimalen.
    public string SelectedBoekPrijsFormatted => SelectedBoek != null ? $"€ {SelectedBoek.Prijs:N2}" : string.Empty;

    public string SelectedKlantNaam => SelectedKlant?.Naam ?? string.Empty;
    public string SelectedKlantEmail => SelectedKlant?.Email ?? string.Empty;
    public string SelectedKlantAdres => SelectedKlant?.Adres ?? string.Empty;

    private async void LoadData()
    {
        try
        {
            var boeken = await _api.GetBoeken();
            Boeken.Clear();
            foreach (var b in boeken) Boeken.Add(b);

            // For now fetch klanten from a new endpoint if exists
            try
            {
                var klanten = await _api.GetKlanten();
                Klanten.Clear();
                foreach (var k in klanten) Klanten.Add(k);
            }
            catch { }
        }
        catch { }
    }

    private void Validate()
    {
        KlantNaamError = string.Empty;
        EmailError = string.Empty;
        BoekTitelError = string.Empty;
        PrijsError = string.Empty;
        AantalError = string.Empty;

        if (string.IsNullOrWhiteSpace(KlantNaam))
            KlantNaamError = "Klantnaam is verplicht";

        if (string.IsNullOrWhiteSpace(Email))
            EmailError = "Email is verplicht";
        else
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(Email);
                if (addr.Address != Email)
                    EmailError = "Ongeldig emailadres";
            }
            catch
            {
                EmailError = "Ongeldig emailadres";
            }
        }

        if (SelectedBoek == null)
            BoekTitelError = "Boek moet geselecteerd worden";

        if (Prijs <= 0)
            PrijsError = "Prijs moet groter zijn dan 0";

        if (Aantal <= 0)
            AantalError = "Aantal moet groter zijn dan 0";

        // update flags and notify
        NotifyChanged(nameof(KlantNaamError));
        NotifyChanged(nameof(EmailError));
        NotifyChanged(nameof(BoekTitelError));
        NotifyChanged(nameof(PrijsError));
        NotifyChanged(nameof(AantalError));

        HasKlantNaamError = !string.IsNullOrEmpty(KlantNaamError);
        HasEmailError = !string.IsNullOrEmpty(EmailError);
        HasBoekTitelError = !string.IsNullOrEmpty(BoekTitelError);
        HasPrijsError = !string.IsNullOrEmpty(PrijsError);
        HasAantalError = !string.IsNullOrEmpty(AantalError);

        IsValid = string.IsNullOrEmpty(KlantNaamError) && string.IsNullOrEmpty(EmailError) && string.IsNullOrEmpty(BoekTitelError) && string.IsNullOrEmpty(PrijsError) && string.IsNullOrEmpty(AantalError);
        NotifyChanged(nameof(CanSubmit));
    }

    private async Task PlaatsOrder()
    {
        IsBusy = true;
        ErrorMessage = string.Empty;
        SalesforceId = string.Empty;
        SapStatus = string.Empty;

        try
        {

            // Create order using selected BoekId and KlantId
            var dto = new Demo.Models.OrderCreateDto
            {
                KlantId = SelectedKlant?.Id ?? Guid.Empty,
                BoekId = SelectedBoek?.Id ?? Guid.Empty,
                Aantal = Aantal
            };

            var response = await _api.StuurOrderCreate(dto);

            if (response != null)
            {
                SalesforceId = response.SalesforceOrderId ?? string.Empty;
                SapStatus = response.SapStatus ?? string.Empty;
                ErrorMessage = response.Bericht ?? string.Empty;
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }
}
