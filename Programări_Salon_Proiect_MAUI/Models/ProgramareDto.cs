using System;

namespace Programări_Salon_Proiect_MAUI.Models;

public class ProgramareDto
{
    public int Id { get; set; }
    public DateTime DataOra { get; set; }

    public int ServiceId { get; set; }
    public string? ServiceName { get; set; }

    public int ClientId { get; set; }
    public string? ClientEmail { get; set; }
}
