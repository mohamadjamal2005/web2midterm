using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using BLL.DTOs;
using DAL.Models;

namespace BLL.Mapping
{
    public class RegistrationProfile : Profile
    {
        public RegistrationProfile()
        {
            CreateMap<CreateRegistrationDto, Registration>();
            CreateMap<Registration, RegistrationDto>();
        }
    }
}
