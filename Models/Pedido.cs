namespace FloriculturaMvc.Models
{
    public class Pedido
    {
        public int PedidoId { get; set; }

        public int ClienteId { get; set; }
        public Cliente? Cliente { get; set; }

        public DateTime Data { get; set; }
        public decimal ValorTotal { get; set; }

        public ICollection<ItemPedido> Itens { get; set; } = new List<ItemPedido>();
    }
}
