using System.ComponentModel.DataAnnotations;

namespace ktraweb3.Models
{
    public class HvtComputer
    {
        [Key]
        public int HvtComId { get; set; }

        [Required(ErrorMessage = "Tên máy tính không được để trống")]
        [StringLength(50)]
        public string HvtComName { get; set; }

        [Range(100, 5000, ErrorMessage = "Giá phải nằm trong khoảng 100 - 5000")]
        public decimal HvtComPrice { get; set; }

        [Required(ErrorMessage = "Phải nhập tên file ảnh")]
        [RegularExpression(@".*\.(jpg|png|gif|tiff)$", ErrorMessage = "Ảnh phải có đuôi .jpg, .png, .gif, hoặc .tiff")]
        public string HvtComImage { get; set; }

        [Display(Name = "Còn hàng")]
        public bool HvtComStatus { get; set; }
    }
}
