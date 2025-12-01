using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KonyvtarShared
{
    public class Books
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public virtual int id { get; set; }
        [Required]
        [RegularExpression(@"\S+", ErrorMessage = "Name cannot be only whitespace.")]
        public virtual string Name { get; set; }
        [Required]
        [RegularExpression(@"\S+", ErrorMessage = "Author cannot be only whitespace.")]
        public virtual string Author { get; set; }
        [Required]
        [RegularExpression(@"\S+", ErrorMessage = "Publisher cannot be only whitespace.")]
        public virtual string Publisher { get; set; }

        [Range(typeof(DateTime), "0001-01-01", "3000-12-31", ErrorMessage = "Date must be between 0001 and 3000.")]
        public virtual DateTime? Date { get; set; }



    }
}
