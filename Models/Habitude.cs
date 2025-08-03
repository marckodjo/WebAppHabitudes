namespace WebAppHabitudes.Models
{
    public class Habitude
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Frequence { get; set; }
        public DateTime? DerniereSaisie { get; set; }
        public string Notes { get; set; }

    }
}
