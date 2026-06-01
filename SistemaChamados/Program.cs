using SistemaChamados;

User user1 = new User();
user1.Id = 1;
user1.Name = "Maria";
user1.Email = "maria@empresa.com";
user1.Password = "123456";

User user2 = new User();
user2.Id = 2;
user2.Name = "João";
user2.Email = "joão@empresa.com";
user2.Password = "654321";

user1.Display();
user2.Display();

Ticket ticket1 = new Ticket();
ticket1.Id = 1;
ticket1.Title = "Problema de acesso";
ticket1.Description = "Quando tento acessar fala que o serviço não está disponivel";
ticket1.Status = "Aberto";
ticket1.UserId = 1;
ticket1.DateCreated = DateTime.Now;

Ticket ticket2 = new Ticket();
ticket2.Id = 2;
ticket2.Title = "Problemas ao ligar computador";
ticket2.Description = "O computador não liga, fica apenas com a luz acesa";
ticket2.Status = "Aberto";
ticket2.UserId = 2;
ticket2.DateCreated = DateTime.Now;

ticket1.Display();
ticket2.Display();