namespace Infrastructure.iterfaces;

public interface Appointment
{
    Task<List<Appointment>> GetAllAppointments();
    Task<Appointment> GetAppointmentById(int id);
    Task AddAppointment(Appointment appointment);
    Task UpdateAppointment(Appointment appointment);
    Task DeleteAppointment(int id);
}
