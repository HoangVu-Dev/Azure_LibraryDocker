using System.ComponentModel.DataAnnotations;

namespace Azure_LibraryManagement.DTOs;

// Dữ liệu gửi lên khi thêm thể loại
public class CategoryCreateDto
{
    [Required(ErrorMessage = "Tên thể loại là bắt buộc.")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
}

// Dữ liệu trả về
public record CategoryDto(int Id, string Name, int BookCount);