namespace SV22T1020620.Models.ShopFix
{
    public class ChangePasswordInput
    {
        public string OldPassword { get; set; } = "";
        public string NewPassword { get; set; } = "";
        public string ConfirmPassword { get; set; }
    }
}
