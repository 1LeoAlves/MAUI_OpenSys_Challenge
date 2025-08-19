namespace ExploradorDePaises.Models
{
    public class Country
    {
        public Name Name { get; set; } = new Name();

        public string[]? Capital { get; set; }

        public string Region { get; set; } = string.Empty;

        public Dictionary<string, Currency> Currencies { get; set; } = new();

        public Flags Flags { get; set; } = new Flags();

        public Country() { }
    }
}
