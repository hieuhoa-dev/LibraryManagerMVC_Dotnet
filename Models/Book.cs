using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class Book
    {
        [Key]
        public int BookId { get; set; }

        [Required(ErrorMessage = "Tên sách là bắt buộc")]
        [StringLength(200, MinimumLength = 1, ErrorMessage = "Tên sách phải có từ 1 đến 200 ký tự")]
        [Display(Name = "Tên sách")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "ISBN là bắt buộc")]
        [StringLength(20, MinimumLength = 10, ErrorMessage = "ISBN phải có từ 10 đến 20 ký tự")]
        [Display(Name = "Mã ISBN")]
        public string ISBN { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên tác giả là bắt buộc")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Tên tác giả phải có từ 1 đến 100 ký tự")]
        [Display(Name = "Tác giả")]
        public string Author { get; set; } = string.Empty;

        [Required(ErrorMessage = "Năm xuất bản là bắt buộc")]
        [Range(1000, 2025, ErrorMessage = "Năm xuất bản phải từ 1000 đến 2025")]
        [Display(Name = "Năm xuất bản")]
        public int PublishedYear { get; set; }

        [Required(ErrorMessage = "Danh mục là bắt buộc")]
        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn danh mục")]
        [Display(Name = "Danh mục")]
        public int CategoryId { get; set; }
        
        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }
    }
}
