using System;
using System.Collections.Generic;

namespace WinForms_Microsoft_10.Models;

public partial class Role
{
    public int Id { get; set; }

    public string RoleName { get; set; } = null!;

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}

public enum Roles
{
    Unotirized = 0,
    Client = 5,
    Manager = 2,
    Administrator = 1
}