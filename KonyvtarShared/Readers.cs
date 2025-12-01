using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KonyvtarProjekt.Classes
{
    public class Readers
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public virtual int id { get; set; }
        [Required]
        [RegularExpression(@"\S+", ErrorMessage = "Author cannot be only whitespace.")]
        public virtual string Name { get; set; }
        [Required]
        [RegularExpression(@"\S+", ErrorMessage = "Author cannot be only whitespace.")]
        public virtual string Address { get; set; }
        [Range(typeof(DateTime), "1900-01-01", "3000-12-31", ErrorMessage = "Date must be between 1900 and 3000.")]
        public virtual DateTime? Date { get; set; }

    }
}
