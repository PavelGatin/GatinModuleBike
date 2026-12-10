using System;
using System.Collections.Generic;

namespace GatinModuleBike.Models;

public partial class Order
{
    public int Id { get; set; }

    public DateTime? OrderDate { get; set; }

    public DateTime? DeliveryDate { get; set; }

    public int? PickupPointId { get; set; }

    public int? UserId { get; set; }

    public double? PickupCode { get; set; }

    public int? StatusId { get; set; }

    public virtual PickupPoint? PickupPoint { get; set; }

    public virtual ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();

    public virtual User? User { get; set; }
    public virtual StatusOrder? Status { get; set; }
}
