using System;
using System.Collections.Generic;

namespace WinForms_Microsoft_10.Models;

public partial class Suplier
{
    public int Id { get; set; }

    public string SupplierName { get; set; } = null!;

    public virtual ICollection<Tovar> Tovars { get; set; } = new List<Tovar>();
}
