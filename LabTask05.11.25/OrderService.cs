using System;
using System.Collections.Generic;
using System.Text;

namespace LabTask05._11._25
{
    internal class OrderService
    {
        private Repository<Order> _orderRepository;
        private Repository<Product> _productRepository;
        private Repository<Customer> _customerRepository;
        public OrderService(Repository<Order> orderRepository, Repository<Product> productRepository,
                            Repository<Customer> customerRepository)
        {
            _orderRepository = orderRepository;
            _productRepository = productRepository;
            _customerRepository = customerRepository;
        }

        public void CreateOrder(Order order)
        {
            var customer = _customerRepository.FindByID(order.CustomerId);
            var product = _productRepository.FindByID(order.ProductId); 

            if (customer == null || product == null)
            {
                Console.WriteLine(" Customer ve ya Product tapılmadı!");
                return;
            }

            Order newOrder = new Order
            {
                Id = _orderRepository.GetAll().Count + 1,
                CustomerId = order.CustomerId,
                ProductId = order.CustomerId,
                Quantity = order.CustomerId
            };

            _orderRepository.Add(newOrder);
            Console.WriteLine($"Yeni sifariş yaradıldı: {customer.FullName} -> {product.Name} -> {order.Quantity}");
        }
    }
}
