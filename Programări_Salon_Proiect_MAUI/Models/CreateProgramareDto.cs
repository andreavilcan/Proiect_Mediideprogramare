using System;

namespace Programări_Salon_Proiect_MAUI.Models;

public class CreateProgramareDto
{
    public int ServiceId { get; set; }
    public DateTime DataOra { get; set; }
    public string ClientEmail { get; set; } = "";
}