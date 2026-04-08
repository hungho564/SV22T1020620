using System.ComponentModel.DataAnnotations;

namespace SV22T1020620.Models.ShopFix
{
    public class OrderInput
    {
        [Required(ErrorMessage = "Vui lòng nhập tỉnh/thành")]
        public string DeliveryProvince { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ")]
        public string DeliveryAddress { get; set; }
    }
}