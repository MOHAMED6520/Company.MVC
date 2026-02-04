using System.ComponentModel.DataAnnotations;

namespace Company.MVC.PL.Dtos
{
    public class DepartmentActionDto
    {
       
        [Required(ErrorMessage = "Code is Required !")]
        public string Code { get; set; }

        [MaxLength(15, ErrorMessage = "maxleanth is Required !")]
        [Required(ErrorMessage = "Name is Required !")]
        public string Name { get; set; }

        [Required(ErrorMessage = "CreateAt is Required !")]
        public DateTime CreateAt { get; set; }
   
    }
}
