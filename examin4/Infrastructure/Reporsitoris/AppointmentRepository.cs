using Dapper;
using Domain.Data;
using Infrastructure.iterfaces;

namespace Infrastructure.Repositories;

public class AppointmentRepository
{
    public void AddAppointment(Appointment appointment)
    {
        using var connection = Database.Connection();
        connection.Open();

        string query = @"
            INSERT INTO appointments
            (doctor_id, patient_id, appointment_date, description)
            VALUES
            (@DoctorId, @PatientId, @AppointmentDate, @Description)";

        connection.Execute(query, appointment);
    }

    public List<Appointment> GetAllAppointments()
    {
        using var connection = Database.Connection();
        connection.Open();

        string query = "SELECT * FROM appointments";

        return connection.Query<Appointment>(query).ToList();
    }

    public void DeleteAppointment(int id)
    {
        using var connection = Database.Connection();
        connection.Open();

        string query = "DELETE FROM appointments WHERE appointment_id = @id";

        connection.Execute(query, new { id });
    }
}