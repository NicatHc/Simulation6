using System.ComponentModel.DataAnnotations;

namespace RealSimulation6.ViewModels.Account
{
    public class LoginVM
    {
        [MinLength(3, ErrorMessage = "melumat azi 3 simvol olmalidir")]
        [MaxLength(30, ErrorMessage = "meulumat en cox 30 simvol olmalidir")]
        public string UserName { get; set; }
        [DataType(DataType.Password)]
        public string Password { get; set; }

        public bool IsPersistent { get; set; }

    }
}
