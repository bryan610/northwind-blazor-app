using System;
using System.Collections.Generic;

namespace Northwind.Api.Data;

public partial class Order_Subtotals
{
    public int OrderID { get; set; }

    public decimal? Subtotal { get; set; }
}
