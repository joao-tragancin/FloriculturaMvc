namespace FloriculturaMvc.Models
{
    public class ItemPedido
    {
        public int ItemPedidoId { get; set; }

        public int PedidoId { get; set; }
        public Pedido? Pedido { get; set; }

        public int FlorId { get; set; }
        public Flor? Flor { get; set; }

        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
    }
}
