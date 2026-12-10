using System;
using System.Collections.Generic;

namespace GatinModuleBike.Models;

public partial class Storage
{
    public int Id { get; set; }

    public int? ProductId { get; set; }

    public int? Count { get; set; }

    public virtual Product? Product { get; set; }
}
