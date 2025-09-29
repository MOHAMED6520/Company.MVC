using AutoMapper;
using Company.MVC.DAL.Models;
using Company.MVC.PL.Dtos;
using System.ComponentModel.DataAnnotations;

namespace Company.MVC.PL.Mapping
{
    public class EmployeeProfile:Profile
    {
        public EmployeeProfile()
        {
            CreateMap<EmployeeActionsDto, Employee>().ReverseMap();
        }
    }
}
