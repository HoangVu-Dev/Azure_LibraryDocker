using System.ComponentModel.DataAnnotations;

namespace Azure_LibraryManagement.Models;

public class Category
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    // One-to-Many: một thể loại có nhiều sách
    public List<Book> Books { get; set; } = new();
}