using System;
using System.Collections.Generic;

namespace TexnoMarket.Models;

public partial class Employee
{
    public int Id { get; set; }

    public string FullName { get; set; } = null!;

    public string Position { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public int UserId { get; set; }

    public virtual ICollection<Equipment> Equipment { get; set; } = new List<Equipment>();

    public virtual User User { get; set; } = null!;
}
