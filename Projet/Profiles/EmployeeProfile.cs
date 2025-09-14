using AutoMapper;
using Projet.Data;
using Projet.Dtos;

namespace Projet.Mappings
{
    public class EmployeeProfile : Profile
    {
        public EmployeeProfile()
        {
            
            CreateMap<employeeCreateDto, Employee>();

          
            CreateMap<Employee, employeeCreateDto>();

            CreateMap<EmployeeUpdateDto, Employee>();
        }
    }
}
