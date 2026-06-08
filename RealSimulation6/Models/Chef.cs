using RealSimulation6.Models.Base;
using System.ComponentModel.DataAnnotations;

namespace RealSimulation6.Models
{
    public class Chef : BaseEntity
    {
        [Required(ErrorMessage ="Melumat daxil edilmelidir")]
        [MinLength(2,ErrorMessage ="Melumat en azi 2 simvol olmalidir")]
        [MaxLength(20, ErrorMessage = "Melumat en cox 20 simvol olmalidir")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Melumat daxil edilmelidir")]
        [MinLength(2, ErrorMessage = "Melumat en azi 2 simvol olmalidir")]
        [MaxLength(20, ErrorMessage = "Melumat en cox 20 simvol olmalidir")]
        public string Status { get; set; }
        [Required(ErrorMessage = "Melumat daxil edilmelidir")]
        [MinLength(2, ErrorMessage = "Melumat en azi 2 simvol olmalidir")]
        [MaxLength(20, ErrorMessage = "Melumat en cox 20 simvol olmalidir")]
        public string Description { get; set; }
        public string Image {  get; set; }
    }
}
