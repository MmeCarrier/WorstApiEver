namespace WorstApiEver.Domain.Entities
{
    public class Films
    {
        public Films(int id, string nom, string name)
        {
            Id = id;
            Nom = nom;
            Name = name;
        }

        public int Id { get; } // sans ces public, swagger n'affichait rien
        public string Nom { get; }
        public string Name { get; }
    }
}
