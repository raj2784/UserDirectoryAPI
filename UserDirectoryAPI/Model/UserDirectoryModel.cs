using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UserDirectoryAPI.Model
{
    public class UserDirectoryModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(50)")]
        [StringLength(100, MinimumLength =2)]
        public string? Name { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(100)")]
        [Range(0, 120)]
        public int? Age { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(20)")]       
        public string? City { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(10)")]       
        public string? State { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(10)")]
        [StringLength(10, MinimumLength = 4)]
        public string? Pincode { get; set; }
    
    }
}
