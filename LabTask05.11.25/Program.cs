using LabTask05._11._25;

Repository<Order> orderRepository = new Repository<Order>();
Repository<Product> productRepository = new Repository<Product>();
Repository<Customer> customerRepository = new Repository<Customer>();

Customer customer = new Customer();
customer.Email = "Nihadqasimov214@gmail.com";
customer.FullName = "Nihad Qasimov";
customer.Id = 1;
Customer customer2 = new Customer();
customer2.Email = "muradqasimov214@gmail.com";
customer2.FullName = "Murad Qasimov";
customer2.Id = 2;
customerRepository.Add(customer);
customerRepository.Add(customer2);
Product product = new Product();
product.Name = "Alma";
product.Price = 10;
product.Id = 1;
Product product2 = new Product();
product2.Name = "armud";
product2.Price = 11;
product2.Id = 2;
productRepository.Add(product2);
productRepository.Add(product);
Order order = new Order();
order.ProductId = 1;
order.CustomerId = 2;
order.Quantity = 2;
orderRepository.Add( order);


OrderService orderService = new OrderService(orderRepository, productRepository, customerRepository);
orderService.CreateOrder(order);
NonGenericStorage storage = new NonGenericStorage();
storage.Add(product);
storage.Add(customer);
storage.Add(order);
storage.GetAll();