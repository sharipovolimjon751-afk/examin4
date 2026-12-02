namespace Domain.Models;

public class Patients
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string Diagnosis { get; set; } = null!;
    public required string PatientName { get; set; }
  
    public required string Gender { get; set; }

}
