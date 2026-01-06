using System.ComponentModel.DataAnnotations;

namespace Programări_Salon_Proiect_Data.Models;

public class Service
{
    public int Id { get; set; }

    [Required]
    [MaxLength(60)]
    public string Nume { get; set; } = string.Empty;

    [Range(10, 480)]
    public int DurataMinute { get; set; }

    [Range(0, 10000)]
    public decimal Pret { get; set; }
}