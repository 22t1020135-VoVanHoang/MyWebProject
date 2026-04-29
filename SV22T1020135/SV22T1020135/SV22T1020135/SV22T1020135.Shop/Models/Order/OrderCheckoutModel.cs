using System.ComponentModel.DataAnnotations;

namespace SV22T1020135.Shop.Models.Order;

public class OrderCheckoutModel
{
    [Required(ErrorMessage = "Vui lòng nhập người nhận")]
    public string ReceiverName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập tỉnh/thành")]
    public string Province { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập địa chỉ")]
    public string Address { get; set; } = string.Empty;

    public string? Note { get; set; }
}