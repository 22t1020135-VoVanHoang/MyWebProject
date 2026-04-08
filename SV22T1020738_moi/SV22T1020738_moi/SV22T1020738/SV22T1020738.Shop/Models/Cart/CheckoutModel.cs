using System.ComponentModel.DataAnnotations;

namespace SV22T1020738.Shop.Models.Cart;

public class CheckoutModel
{
    [Required(ErrorMessage = "Vui lòng nhập tên người nhận")]
    public string ReceiverName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập tỉnh/thành")]
    public string Province { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng")]
    public string Address { get; set; } = string.Empty;

    public string Note { get; set; } = string.Empty;
}
