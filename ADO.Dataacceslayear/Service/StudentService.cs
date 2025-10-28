using System.Data;
using ADO.BussenessLayer.Interface;
using ADO.Models.Models;
using Microsoft.Data.SqlClient;

namespace ADO.Dataacceslayear.Service
{
    public  class StudentService  : IStudentService
    {
        public int Create(StudentDTO studentDTO)
        {
            try
            {
                SqlConnection con = new SqlConnection("Server=.;Database=Student;Integrated security=True;TrustServerCertificate=True;");
                con.Open();
                SqlCommand cmd = new SqlCommand("CreateStudent", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Name", studentDTO.Name);
                cmd.Parameters.AddWithValue("@Address", studentDTO.Address);
                cmd.Parameters.AddWithValue("@Subject", studentDTO.Subject);
                cmd.Parameters.AddWithValue("@Gender", studentDTO.Gender);
                return cmd.ExecuteNonQuery();
                con.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }



        }
        public List<StudentDTO> list()
        {
            List<StudentDTO> list = new List<StudentDTO>();
            SqlConnection con = new SqlConnection("Server=.;Database=Student;Integrated security=True;TrustServerCertificate=True;");
            con.Open();
            SqlCommand cmd = new SqlCommand("StudentList", con);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataReader read = cmd.ExecuteReader();
            while (read.Read())
            {
                var student = new StudentDTO()
                {
                    Id = Convert.ToInt32(read["ID"]),
                    Name = Convert.ToString(read["Name"]),
                    Address = Convert.ToString(read["Address"]),
                    Subject = Convert.ToString(read["Subject"]),
                    Gender = Convert.ToString(read["Gender"]),
                };
                list.Add(student);
            }
            return list;
        }
        public int Delete(int Id)
        {
            SqlConnection con = new SqlConnection("Server=.;Database=Student;Integrated security=True;TrustServerCertificate=True;");
            con.Open();
            SqlCommand cmd = new SqlCommand("DeleteStudent", con);
            cmd.Parameters.AddWithValue("Id", Id);
            cmd.CommandType = CommandType.StoredProcedure;
            var result = cmd.ExecuteNonQuery();
            return result;
            con.Close();
        }
        public StudentDTO GetById(int Id)
        {
            StudentDTO studentDTO = new StudentDTO();
            SqlConnection con = new SqlConnection("Server=.;Database=Student;Integrated security=True;TrustServerCertificate=True;");
            SqlCommand cmd = new SqlCommand("GetStudentById", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id", Id);
            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                studentDTO.Id = Convert.ToInt32(reader["Id"]);
                studentDTO.Name = reader["Name"].ToString();
                studentDTO.Address = reader["Address"].ToString();
                studentDTO.Subject = reader["Subject"].ToString();
                studentDTO.Gender = reader["Gender"].ToString();
            }

            return studentDTO;
        }
        public int Update(StudentDTO studentDTO)
        {
            SqlConnection con = new SqlConnection("Server=.;Database=Student;Integrated security=True;TrustServerCertificate=True;");
            {
                SqlCommand cmd = new SqlCommand("UpdateStudent", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", studentDTO.Id);
                cmd.Parameters.AddWithValue("@Name", studentDTO.Name);
                cmd.Parameters.AddWithValue("@Address", studentDTO.Address);
                cmd.Parameters.AddWithValue("@Subject", studentDTO.Subject);
                cmd.Parameters.AddWithValue("@Gender", studentDTO.Gender);
                con.Open();
                var result = cmd.ExecuteNonQuery();
                return result;
            }

        }
    }
}
