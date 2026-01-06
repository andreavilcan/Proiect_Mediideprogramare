using System.ComponentModel.DataAnnotations;

namespace Programări_Salon_Proiect_Data.Models;

public class Programare
{
    public int Id { get; set; }

    [Required]
    public DateTime DataOra { get; set; }

    public int ClientId { get; set; }
    public Client? Client { get; set; }

    public int ServiceId { get; set; }
    public Service? Service { get; set; }

    [MaxLength(200)]
    public string? Observatii { get; set; }
}