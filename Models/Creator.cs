using System;
using System.Collections.Generic;

namespace WinForms_Microsoft_10.Models;

public partial class Creator
{
    public int Id { get; set; }

    public string Creator1 { get; set; } = null!;

    public virtual ICollection<Tovar> Tovars { get; set; } = new List<Tovar>();
}
