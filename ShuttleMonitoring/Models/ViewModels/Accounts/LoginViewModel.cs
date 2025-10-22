using System.ComponentModel.DataAnnotations;

namespace ShuttleMonitoring.Models.ViewModels.Accounts
{
    public class LoginViewModel
    {
        public string UserName { get; set; }
        [Required, DataType(DataType.Password)]
        public string Password { get; set; }
        //public string Role { get; set; }

    }
}
