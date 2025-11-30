using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KonyvtarProjekt.Classes
{
    public class Readers
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public string RN { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Address { get; set; }
        [Range(typeof(DateOnly), "1990-01-01", "3000-12-31")]
        public DateOnly Date { get; set; }

    }
}
