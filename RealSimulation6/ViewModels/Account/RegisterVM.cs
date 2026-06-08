using System.ComponentModel.DataAnnotations;

namespace RealSimulation6.ViewModels.Account
{
    public class RegisterVM
    {
        [MinLength(3,ErrorMessage ="melumat azi 3 simvol olmalidir")]
        [MaxLength(30,ErrorMessage ="meulumat en cox 30 simvol olmalidir")]
        public string UserName { get; set; }
        [MinLength(3, ErrorMessage = "melumat azi 3 simvol olmalidir")]
        [MaxLength(30, ErrorMessage = "meulumat en cox 30 simvol olmalidir")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [DataType(DataType.Password)]
        [Compare(nameof(Password))]
        public string ConfirmPassword { get; set; }
    }
}
