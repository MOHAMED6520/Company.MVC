using AutoMapper;
using Company.MVC.DAL.Models;
using Company.MVC.PL.Dtos;
using System.ComponentModel.DataAnnotations;

namespace Company.MVC.PL.Mapping
{
    public class DepartmentProfile : Profile
    {
        public DepartmentProfile()
        {
            CreateMap<DepartmentActionDto, Department>().ReverseMap();
        }
    }
}
