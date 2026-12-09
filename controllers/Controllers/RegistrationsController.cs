using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BLL.DTOs;
using BLL.Services;
using BLL.ApiResults;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistrationsController : ControllerBase
    {
        private readonly IRegistrationService _registrationService;

        public RegistrationsController(IRegistrationService registrationService)
        {
            _registrationService = registrationService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRegistrations()
        {
            IEnumerable<RegistrationDto> registrations;
            try
            {
                var response = await _registrationService.GetAllRegistrations();
                return StatusCode((int)response.Status, response);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetRegistrationById(int id)
        {
            RegistrationDto registration;
            try
            {
                var response = await _registrationService.GetRegistrationById(id);
                return StatusCode((int)response.Status, response);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddRegistration(CreateRegistrationDto createRegistrationDto)
        {
            RegistrationDto registration;
            try
            {
                var response = await _registrationService.AddRegistration(createRegistrationDto);
                return StatusCode((int)response.Status, response);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveRegistration(int id)
        {
            try
            {
                var response = await _registrationService.RemoveRegistration(id);
                return StatusCode((int)response.Status, response);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
