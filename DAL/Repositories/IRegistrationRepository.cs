using DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repositories
{
    public interface IRegistrationRepository
    {
        public Task<Student> AddStudent(Student student);
        public Task<Student> RemoveStudent(Student student);
        public Task<IEnumerable<Student>> GetAllStudents();
        public Task<Student> GetStudentById(int studentId);
    }
}
