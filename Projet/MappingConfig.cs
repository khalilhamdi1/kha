using AutoMapper;
using Projet.Data;
using Projet.Dtos;

namespace Projet
{
    public class MappingConfig : Profile
    {
        public MappingConfig()
        {
            CreateMap<employeeCreateDto, Employee>();
        }
    }
}