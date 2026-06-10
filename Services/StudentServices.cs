
using StudentAPI.Models;

namespace StudentAPI.Services
{
    public class StudentServices
    {
        private readonly StudentRepository _repo;

        public StudentServices(StudentRepository repo)
        {
            _repo = repo;
        }

        public List<StudentManagement> GetStudents()
        {
            return _repo.GetStudents();
        }
    }
}