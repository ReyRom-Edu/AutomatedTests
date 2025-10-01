using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Orders
{
    public class OrderService
    {
        IEventBus _eventBus;
        IOrderRepository _orderRepository;

        public OrderService(IOrderRepository repository, IEventBus eventBus) {
            _orderRepository = repository;
            _eventBus = eventBus;
        }   

        public void CreateOrder(int id, string name, string description)
        {
            var order = new Order(id, name, description);

            if (_orderRepository.TrySaveOrder(order))
            {
                _eventBus.Publish(order, "Заказ успешно создан");
            }
            else 
            {
                _eventBus.Publish(order, "Не удалось сохранить заказ");
            }
        }
    }
}
