using Dapper;
using Domain.Data;
using Domain.Models;

namespace Infrastructure.Repositories;

public class PatientRepository
{
    public void AddPatient(Patients patient)
    {
        using var connection = Database.Connection();
        connection.Open();

        string query = @"
            INSERT INTO patients
            (patient_name, age, gender, phone_number)
            VALUES
            (@PatientName, @Age, @Gender, @PhoneNumber)";

        connection.Execute(query, patient);
    }

    public List<Patients> GetAllPatients()
    {
        using var connection = Database.Connection();
        connection.Open();

        string query = "SELECT * FROM patients";

        return connection.Query<Patients>(query).ToList();
    }

    public void DeletePatient(int id)
    {
        using var connection = Database.Connection();
        connection.Open();

        string query = "DELETE FROM patients WHERE patient_id = @id";

        connection.Execute(query, new { id });
    }
}