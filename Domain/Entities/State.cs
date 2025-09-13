namespace Wema.Microservice.Domain.Entities
{
    public class State
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public ICollection<Lga> Lgas { get; set; } = new List<Lga>();
    }
}
