namespace TicketMachine.States
{
    public class TransactionCanceledState : IState
    {
        private TicketMachineContext _context;

        public TransactionCanceledState(TicketMachineContext context)
        {
            _context = context;
        }

        public void SelectTicket()
        {
            Console.WriteLine("Начало новой покупки.");
            _context.CurrentState = new IdleState(_context);
        }

        public void InsertMoney(int amount)
        {
            Console.WriteLine("Транзакция отменена. Начните заново.");
        }

        public void DispenseTicket()
        {
            Console.WriteLine("Отмененная транзакция.");
        }

        public void Cancel()
        {
            Console.WriteLine("Транзакция уже отменена.");
        }
    }
}
