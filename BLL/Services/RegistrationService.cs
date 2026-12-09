using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using BLL.ApiResults;
using BLL.DTOs;
using DAL.Repositories;

namespace BLL.Services
{
    public class RegistrationService : IRegistrationService
    {
        public IRegistrationRepository registrationRepository;
        private readonly IMapper _mapper;

        public RegistrationService(IRegistrationRepository registrationRepository, IMapper mapper)
        {
            this.registrationRepository = registrationRepository;
            _mapper = mapper;
        }

        public async Task<ApiResponse> GetAllRegistrations()
        {
            var response = new ApiResponse();
            var registrations = await registrationRepository.GetAllRegistrations();

            List<RegistrationDto> registrationResponseDtos = new List<RegistrationDto>();

            var registrationResponse = _mapper.Map<IEnumerable<RegistrationDto>>(registrations);

            if (registrationResponse.ToList().Count == 0)
            {
                response.Status = ApiResponseCode.NoContent;
                response.Message = "No registrations found.";
            }
            else
            {
                response.Data = registrationResponse;
            }


            return response;

        }

        public async Task<ApiResponse> GetRegistrationById(int id)
        {
            var response = new ApiResponse();
            var registration = await registrationRepository.GetRegistrationById(id);

            List<RegistrationDto> registrationResponseDtos = new List<RegistrationDto>();

            var registrationResponse = _mapper.Map<RegistrationDto>(registration);

            if (registrationResponse == null)
            {
                response.Status = ApiResponseCode.NotFound;
                response.Message = "this registration is not found.";
            }
            else
            {
                response.Data = registrationResponse;
            }


            return response;

        }

        public async Task<ApiResponse> AddRegistration(CreateRegistrationDto createRegistrationDto)
        {
            var response = new ApiResponse();

            var registration = _mapper.Map<DAL.Models.Registration>(createRegistrationDto);
            var createdRegistration = await registrationRepository.AddRegistration(registration);
            var registrationResponse = _mapper.Map<RegistrationDto>(createdRegistration);

            response.Data = registrationResponse;
            response.Status = ApiResponseCode.Created;

            return response;
        }

        public async Task<ApiResponse> RemoveRegistration(int id)
        {
            var response = new ApiResponse();
            var registration = await registrationRepository.GetRegistrationById(id);

            if (registration == null)
            {
                response.Status = ApiResponseCode.NotFound;
                response.Message = "this registration is not found.";
            }
            else
            {
                await registrationRepository.RemoveRegistration(registration);
                response.Status = ApiResponseCode.Success;
                response.Message = "Registration removed successfully.";
            }

            return response;
        }
    }
}
