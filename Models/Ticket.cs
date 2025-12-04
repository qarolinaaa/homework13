namespace TicketMachine.Models
{
    public class Ticket
    {
        public string Name { get; set; }
        public int Price { get; set; }

        public Ticket(string name, int price)
        {
            Name = name;
            Price = price;
        }
    }
}
