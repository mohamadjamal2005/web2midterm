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
        public async Task<Registration> AddRegistration(Registration registration)
        {
            _context.Add(registration);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while adding the registration.", ex);
            }
            return registration;
        }

        public async Task<Registration> RemoveRegistration(Registration registration)
        {
            _context.Remove(registration);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while removing the registration.", ex);
            }
            return registration;
        }

        public async Task<IEnumerable<Registration>> GetAllRegistrations()
        {
            return await Task.FromResult(_context.registrations);
        }

        public async Task<Registration> GetRegistrationById(int registrationId)
        {
            return await _context.registrations.FindAsync(registrationId);
        }
    }
}
