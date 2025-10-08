using System;
using System.Collections.Generic;

namespace WebAPI_DatabasefirstApproach.Models;

public partial class Product
{
    public int Id { get; set; }

    public string? Nam { get; set; }

    public decimal? Price { get; set; }
}
