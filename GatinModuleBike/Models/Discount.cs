using System;
using System.Collections.Generic;

namespace GatinModuleBike.Models;

public partial class Discount
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public int? Discount1 { get; set; }

    public virtual Product Product { get; set; } = null!;
}
