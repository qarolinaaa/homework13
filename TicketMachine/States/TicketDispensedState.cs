namespace TicketMachine.States
{
    public class TicketDispensedState : IState
    {
        private TicketMachineContext _context;

        public TicketDispensedState(TicketMachineContext context)
        {
            _context = context;
        }

        public void SelectTicket()
        {
            Console.WriteLine("Транзакция завершена. Начните заново.");
        }

        public void InsertMoney(int amount)
        {
            Console.WriteLine("Транзакция завершена.");
        }

        public void DispenseTicket()
        {
            Console.WriteLine("Билет уже выдан.");
        }

        public void Cancel()
        {
            Console.WriteLine("Нечего отменять.");
        }
    }
}
