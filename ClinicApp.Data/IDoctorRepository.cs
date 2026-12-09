using System.Collections.Generic;

namespace ClinicApp.Data
{
    public interface IDoctorRepository
    {
        List<Doctor> GetAll();
        void Add(Doctor doctor);
        void Update(Doctor doctor);
        void Delete(int id);
        List<Specialty> GetSpecialties();
    }
}
