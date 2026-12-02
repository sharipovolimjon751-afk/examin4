using Dapper;
using Domain.Data;
using Domain.Models;

namespace Infrastructure.Repositories;

public class DoctorRepository
{
    public void AddDoctor(Doctor doctor)
    {
        using var connection = Database.Connection();
        connection.Open();

        string query = @"
            INSERT INTO doctors
            (doctor_name, phone_number, specialization)
            VALUES
            (@DoctorName, @PhoneNumber, @Specialization)";

        connection.Execute(query, doctor);
    }

    public List<Doctor> GetAllDoctors()
    {
        using var connection = Database.Connection();
        connection.Open();

        string query = "SELECT * FROM doctors";

        return connection.Query<Doctor>(query).ToList();
    }

    public void DeleteDoctor(int id)
    {
        using var connection = Database.Connection();
        connection.Open();

        string query = "DELETE FROM doctors WHERE doctor_id = @id";

        connection.Execute(query, new { id });
    }
}