using DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repositories
{
    public interface IRegistrationRepository
    {
        public Task<Student> AddStudent(Student student);
    }
}
