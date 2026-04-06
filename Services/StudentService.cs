
using StudentManagementAPI.Models;
using StudentManagementAPI.Repositories;

namespace StudentManagementAPI.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repo;

        public StudentService(IStudentRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<Student>> GetAll()
        {
            return await _repo.GetAll();
        }

        public async Task<Student> Get(int id)
        {
            return await _repo.GetById(id);
        }

        public async Task<Student> Add(Student student)
        {
            student.CreatedDate = DateTime.Now;
            return await _repo.Add(student);
        }

        public async Task Update(Student student)
        {
            await _repo.Update(student);
        }

        public async Task Delete(int id)
        {
            await _repo.Delete(id);
        }
    }
}
