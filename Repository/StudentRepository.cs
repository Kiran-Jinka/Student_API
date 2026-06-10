using System.Data;
using Microsoft.Data.SqlClient;
using StudentAPI.Models;

public class StudentRepository
{
    private readonly string _connectionString;

    public StudentRepository(IConfiguration config)
    {
        _connectionString = config.GetConnectionString("DefaultConnection");
    }

    public List<StudentManagement> GetStudents()
    {
        List<StudentManagement> list = new List<StudentManagement>();

        using (SqlConnection con = new SqlConnection(_connectionString))
        {
            SqlCommand cmd = new SqlCommand("GetALLStudentDetails", con);
            cmd.CommandType = CommandType.StoredProcedure;

            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new StudentManagement
                {
                    StudentId = Convert.ToInt32(reader["StudentId"]),
                    StudentName = reader["StudentName"].ToString(),
                    Rollno = reader["RollNo"].ToString(),
                    Dept = reader["Dept"].ToString(),
                    CreatedDate = Convert.ToDateTime(reader["CreatedDate"])
                });
            }
        }

        return list;
    }
}