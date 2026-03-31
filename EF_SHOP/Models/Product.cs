using System;
using System.Collections.Generic;

namespace EF_SHOP.Models;

public partial class Product
{
    public int Id { get; set; }

    public long Code { get; set; }

    public int BrandId { get; set; }

    public string Name { get; set; } = null!;

    public decimal PriceForSale { get; set; }

    public decimal PriceDealer { get; set; }

    public decimal Weight { get; set; }

    public decimal Depth { get; set; }

    public decimal Height { get; set; }

    public decimal Width { get; set; }

    public int Amount { get; set; }

    public virtual Brand Brand { get; set; } = null!;
}
