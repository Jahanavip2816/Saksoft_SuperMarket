using System;
using System.Collections.Generic;

namespace Super_Market.Web.Models;

public partial class InventoryTransaction
{
    public int TransId { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public string TransType { get; set; } = null!;

    public string? Remarks { get; set; }

    public DateTime? TransDate { get; set; }

    public int UserId { get; set; }

    public virtual Product Product { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
