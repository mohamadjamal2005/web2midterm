using DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repositories
{
    public interface IRegistrationRepository
    {
        public Task<Registration> AddRegistration(Registration registration);
        public Task<Registration> RemoveRegistration(Registration registration);
        public Task<IEnumerable<Registration>> GetAllRegistrations();
        public Task<Registration> GetRegistrationById(int registrationId);
    }
}
