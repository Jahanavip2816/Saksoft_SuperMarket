using System;
using System.Collections.Generic;

namespace Super_Market.Web.Models;

public partial class Order
{
    public int OrderId { get; set; }

    public string InvoiceNo { get; set; } = null!;

    public int? CustomerId { get; set; }

    public int UserId { get; set; }

    public DateTime? OrderDate { get; set; }

    public decimal Subtotal { get; set; }

    public decimal? Discount { get; set; }

    public decimal? TaxAmount { get; set; }

    public decimal NetAmount { get; set; }

    public string? PaymentType { get; set; }

    public virtual Customer? Customer { get; set; }

    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

    public virtual User User { get; set; } = null!;
}
