using System.ComponentModel.DataAnnotations;

namespace SV22T1020135.Shop.Models.Account;

public class LoginModel
{
    [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
    public string Password { get; set; } = string.Empty;
}
