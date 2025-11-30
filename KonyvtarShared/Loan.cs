namespace KonyvtarProjekt.Classes
{
    public class Loan
    {
        public string RN {  get; set; }
        public string IN {  get; set; }
        public DateOnly LoanOut { get; set; }
        public DateOnly LoanIn { get; set; }


    }
}
