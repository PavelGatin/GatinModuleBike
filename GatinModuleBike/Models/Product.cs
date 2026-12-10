using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace GatinModuleBike.Models;

public partial class Product
{
    public int Id { get; set; }

    public string Артикул { get; set; } = null!;

    public string? Name { get; set; }

    public string? Unit { get; set; }

    public double? Price { get; set; }

    public int? SupplierId { get; set; }

    public int? ManufacterId { get; set; }

    public int? CategoryId { get; set; }

    public string? Description { get; set; }

    public string? PhotoLink { get; set; }

    public virtual Category? Category { get; set; }

    public virtual ICollection<Discount> Discounts { get; set; } = new List<Discount>();

    public virtual Manufacturer? Manufacter { get; set; }

    public virtual ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();

    public virtual ICollection<Storage> Storages { get; set; } = new List<Storage>();

    public virtual Supplier? Supplier { get; set; }

    public int TotalStock => Storages?.Sum(s => s.Count ?? 0) ?? 0;

    public double CurrentDiscount
    {
        get
        {
            if (Discounts == null || !Discounts.Any())
                return 0;

            return Discounts.OrderByDescending(d => d.Id).FirstOrDefault()?.Discount1 ?? 0;
        }
    }
    public bool IsBigDiscount => CurrentDiscount > 15;
    public bool IsNull => TotalStock <= 0;
    public string PhotoPath => string.IsNullOrWhiteSpace(PhotoLink)
    ? "/Pictures/picture.png"
    : $"/Pictures/{PhotoLink}";


    public bool HasDiscount => CurrentDiscount > 0;

    public double FinalPrice
    {
        get
        {
            double basePrice = Price ?? 0;
            if (CurrentDiscount > 0)
            {
                return basePrice * (1 - CurrentDiscount / 100.0);
            }
            return basePrice;
        }
    }
}

//dotnet ef dbcontext scaffold "Server=bd-kip.fa.ru;Database=323GatinUP02ModuleBike;User Id=sa;Password=1qaz!QAZ;TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer --output-dir Models