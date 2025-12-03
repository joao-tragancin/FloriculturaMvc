namespace FloriculturaMvc.Models
{
    public class Categoria
    {
        public int CategoriaId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string? Descricao { get; set; }

        public ICollection<Flor> Flores { get; set; } = new List<Flor>();
    }
}
