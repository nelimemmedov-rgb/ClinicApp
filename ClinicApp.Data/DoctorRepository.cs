using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace ClinicApp.Data
{
    public class DoctorRepository : IDoctorRepository
    {
        private readonly string _connectionString;

        public DoctorRepository()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["ClinicDB"].ConnectionString;
        }

        public List<Doctor> GetAll()
        {
            List<Doctor> doctors = new List<Doctor>();
            string sql = @"SELECT d.DoctorId, d.FullName, d.Fee, d.Experience,
                                  d.SpecialtyId, s.Name AS SpecialtyName
                           FROM dbo.Doctors AS d
                           INNER JOIN dbo.Specialties AS s ON s.SpecialtyId = d.SpecialtyId
                           ORDER BY d.DoctorId;";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        doctors.Add(new Doctor
                        {
                            DoctorId = reader.GetInt32(0),
                            FullName = reader.GetString(1),
                            Fee = reader.GetDecimal(2),
                            Experience = reader.GetInt32(3),
                            SpecialtyId = reader.GetInt32(4),
                            SpecialtyName = reader.GetString(5)
                        });
                    }
                }
            }

            return doctors;
        }

        public void Add(Doctor doctor)
        {
            const string sql = @"INSERT INTO dbo.Doctors (FullName, Fee, Experience, SpecialtyId)
                                 VALUES (@fullName, @fee, @experience, @specialtyId);";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                AddDoctorParameters(command, doctor);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void Update(Doctor doctor)
        {
            const string sql = @"UPDATE dbo.Doctors
                                 SET FullName = @fullName, Fee = @fee,
                                     Experience = @experience, SpecialtyId = @specialtyId
                                 WHERE DoctorId = @doctorId;";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                AddDoctorParameters(command, doctor);
                command.Parameters.Add("@doctorId", SqlDbType.Int).Value = doctor.DoctorId;
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            const string sql = "DELETE FROM dbo.Doctors WHERE DoctorId = @doctorId;";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@doctorId", SqlDbType.Int).Value = id;
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public List<Specialty> GetSpecialties()
        {
            List<Specialty> specialties = new List<Specialty>();
            const string sql = "SELECT SpecialtyId, Name FROM dbo.Specialties ORDER BY Name;";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        specialties.Add(new Specialty
                        {
                            SpecialtyId = reader.GetInt32(0),
                            Name = reader.GetString(1)
                        });
                    }
                }
            }

            return specialties;
        }

        private static void AddDoctorParameters(SqlCommand command, Doctor doctor)
        {
            command.Parameters.Add("@fullName", SqlDbType.NVarChar, 100).Value = doctor.FullName;

            SqlParameter feeParameter = command.Parameters.Add("@fee", SqlDbType.Decimal);
            feeParameter.Precision = 10;
            feeParameter.Scale = 2;
            feeParameter.Value = doctor.Fee;

            command.Parameters.Add("@experience", SqlDbType.Int).Value = doctor.Experience;
            command.Parameters.Add("@specialtyId", SqlDbType.Int).Value = doctor.SpecialtyId;
        }
    }
}
