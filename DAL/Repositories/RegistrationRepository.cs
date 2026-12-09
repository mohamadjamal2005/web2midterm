using DAL.Models;
using DAL.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repositories
{
    public class RegistrationRepository : IRegistrationRepository
    {
        private readonly AppDbContext _context;

        public RegistrationRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Student> AddStudent(Student student)
        {
            _context.Add(student);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while adding the student.", ex);
            }
            return student;
        }

        public async Task<Student> RemoveStudent(Student student)
        {
            _context.Remove(student);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while removing the student.", ex);
            }
            return student;
        }

        public async Task<IEnumerable<Student>> GetAllStudents()
        {
            return await Task.FromResult(_context.students);
        }

        public async Task<Student> GetStudentById(int studentId)
        {
            return await _context.students.FindAsync(studentId);
        }
    }
}
