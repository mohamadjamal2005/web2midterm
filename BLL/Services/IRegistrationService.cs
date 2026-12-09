using System;
using System.Collections.Generic;
using System.Text;
using BLL.ApiResults;
using BLL.DTOs;
using DAL.Models;

namespace BLL.Services
{
    public interface IRegistrationService
    {
        public Task<ApiResponse> GetAllRegistrations();
        public Task<ApiResponse> GetRegistrationById(int registrationId);
        public Task<ApiResponse> AddRegistration(CreateRegistrationDto createRegistrationDto);
        public Task<ApiResponse> RemoveRegistration(int registrationId);
    }
}
