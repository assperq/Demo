using System;
using System.Collections.Generic;

namespace WinForms_Microsoft_10.Models;

public partial class Tovar
{
    public string Article { get; set; } = null!;

    public string TovarName { get; set; } = null!;

    public string Messurment { get; set; } = null!;

    public int Cost { get; set; }

    public int SupplierId { get; set; }

    public int CreatorId { get; set; }

    public int CategoryId { get; set; }

    public int CurrentDiscount { get; set; }

    public int CountOnBase { get; set; }

    public string Description { get; set; } = null!;

    public string? Photo { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual Creator Creator { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual Suplier Supplier { get; set; } = null!;
}

