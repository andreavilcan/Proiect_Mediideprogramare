using System.ComponentModel.DataAnnotations;

namespace Programări_Salon_Proiect_Data.Models;

public class Client
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Nume { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string Telefon { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}