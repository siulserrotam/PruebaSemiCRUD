namespace Domain.Entities
{
    class Order
    {
        public int Id { get; private set; }
        public int ClienteId { get; private set; }
        public DateTime Fecha { get; private set; }
        public decimal Total { get; private set; }
        public bool Estado { get; private set; }

        protected Order() { }

        public Order(int id, int clienteId, DateTime fecha, decimal total, bool estado)
        {
            Id = id;
            ClienteId = clienteId;
            Fecha = fecha;
            Total = total;
            Estado = estado;
        }
    }
}
