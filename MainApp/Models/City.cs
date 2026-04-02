using System;

namespace MainApp.Models;

public class City
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Population { get; set; }

    public int CountyId { get; set; }
}
