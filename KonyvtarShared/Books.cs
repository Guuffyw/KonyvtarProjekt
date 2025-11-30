using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KonyvtarShared
{
    public class Books
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Author { get; set; }
        [Required]
        public string Publisher { get; set; }

        [Range(typeof(DateTime), "0001-01-01", "3000-12-31", ErrorMessage = "Date must be between 0001 and 3000.")]
        public DateTime? Date { get; set; }



    }
}
