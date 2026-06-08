using System.ComponentModel.DataAnnotations;

namespace RealSimulation6.ViewModels.Chef
{
    public class UpdateVM
    {
        [Required(ErrorMessage = "Melumat daxil edilmelidir")]
        [MinLength(2, ErrorMessage = "Melumat en azi 2 simvol olmalidir")]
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
        public string? Image { get; set; }
        public IFormFile? Photo {  get; set; }

    }
}
