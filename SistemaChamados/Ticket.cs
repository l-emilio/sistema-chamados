namespace SistemaChamados
{
    public class Ticket
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public int UserId { get; set; }
        public DateTime DateCreated { get; set; }

        public void Display()
        {
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Title: {Title}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Status: {Status}");
            Console.WriteLine($"UserId: {UserId}");
            Console.WriteLine($"DateCreated: {DateCreated}");
            Console.WriteLine();
        }
    }
}