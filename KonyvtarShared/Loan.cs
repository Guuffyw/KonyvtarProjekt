using KonyvtarShared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KonyvtarProjekt.Classes
{
    public class Loan
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public int BookId { get; set; }
        public virtual Books? Book { get; set; }

        [Required]
        
        public int ReaderId { get; set; }
        public virtual Readers? Reader { get; set; }
        public DateTime BorrowedAt { get; set; } = DateTime.Now;
        [Required]
        public DateTime ReturnedAt { get; set; } = DateTime.Today;
    }

}
