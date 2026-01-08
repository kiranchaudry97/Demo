using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Models;

public class OrderResponse
{
    public string SalesforceOrderId { get; set; }
    public string SapStatus { get; set; }
    public string Bericht { get; set; }
}
