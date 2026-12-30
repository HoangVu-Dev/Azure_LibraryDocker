using System.ComponentModel.DataAnnotations;

namespace Azure_LibraryManagement.DTOs;

// Dữ liệu gửi lên khi thêm hoặc cập nhật sách
public class BookSaveDto
{
    [Required(ErrorMessage = "Tên sách không được để trống.")]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tác giả không được để trống.")]
    [StringLength(150)]
    public string Author { get; set; } = string.Empty;

    [Range(0.01, 1_000_000_000, ErrorMessage = "Giá phải lớn hơn 0.")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Số lượng không được âm.")]
    public int Quantity { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "CategoryId không hợp lệ.")]
    public int CategoryId { get; set; }
}

// Dữ liệu trả về: sách kèm tên thể loại
public record BookDto(int Id, string Title, string Author, decimal Price, int Quantity, int CategoryId, string CategoryName);