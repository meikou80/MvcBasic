namespace MvcBasic.Models
{
    public class Member
    {
        public int Id {get; set; }
        public string Name {get; set; } = string.Empty;
        public string Email {get; set; } = string.Empty;
        public DateTime Birth {get; set; }
        public bool Married {get; set; }
        public string Memo {get; set; } = string.Empty;
    }
}
