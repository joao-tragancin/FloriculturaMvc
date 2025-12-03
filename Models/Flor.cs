namespace FloriculturaMvc.Models
{
    public class Flor
    {
        public int FlorId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string? Cor { get; set; }
        public string? Tamanho { get; set; }
        public decimal Preco { get; set; }
        public int Estoque { get; set; }

        public int CategoriaId { get; set; }
        public Categoria? Categoria { get; set; }

        public ICollection<ItemPedido> ItensPedido { get; set; } = new List<ItemPedido>();
    }
}
