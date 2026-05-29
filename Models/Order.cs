using System;
using System.Collections.Generic;

namespace WinForms_Microsoft_10.Models;

public partial class Order
{
    public int OrderId { get; set; }

    public string Article { get; set; } = null!;

    public int Count { get; set; }

    public string DateOrder { get; set; } = null!;

    public DateOnly DateDelivery { get; set; }

    public int Adress { get; set; }

    public int ClientName { get; set; }

    public int GetCode { get; set; }

    public string Status { get; set; } = null!;

    public virtual Adress AdressNavigation { get; set; } = null!;

    public virtual Tovar ArticleNavigation { get; set; } = null!;

    public virtual User ClientNameNavigation { get; set; } = null!;
}
