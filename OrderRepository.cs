namespace NiniCRM2
{
    public class OrderRepository : BaseRepository<Order>
    {
        public OrderRepository(string filePath) : base(filePath)
        {
            if (_items.Any()) _nextId = _items.Cast<Order>().Max(o => o.Id) + 1;
        }

        public List<Order> GetOrdersByClientId(int clientId) =>
            _items.Cast<Order>().Where(o => o.ClientId == clientId).ToList();
    }
}