using Library.Orders;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTests
{
    public class OrderServiceTests
    {
        Mock<IEventBus> mockEventBus;
        Mock<IOrderRepository> mockRepository;

        public OrderServiceTests() 
        { 
            mockEventBus = new Mock<IEventBus> ();
            mockRepository = new Mock<IOrderRepository> ();
            var order = new Order(1, "Test", "TestDecription");
            //mockRepository.Setup(x => x.TrySaveOrder(It.IsAny<Order>())).Returns(true);
            mockRepository.Setup(x => x.TrySaveOrder(It.Is<Order>(x=>x.Id == 1 && x.Name == "Test" && x.Description == "TestDecription"))).Returns(true);
        }


        [Fact]
        public void CreateOrder_WithCorrectData_SendSuccessMessage()
        {
            OrderService service = new OrderService(mockRepository.Object, mockEventBus.Object);

            service.CreateOrder(1, "Test", "TestDecription");
            var order = new Order(1, "Test", "TestDecription");

            mockEventBus.Verify(x => x.Publish(It.IsAny<Order>(), "Заказ успешно создан"));
        }

    }
}
