using System;
using System.Collections.Generic;

namespace GatinModuleBike.Models;

public partial class Purchase
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public int Count { get; set; }

    public int OrderId { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}
