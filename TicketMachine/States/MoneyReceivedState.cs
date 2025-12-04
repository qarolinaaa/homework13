namespace TicketMachine.States
{
    public class MoneyReceivedState : IState
    {
        private TicketMachineContext _context;

        public MoneyReceivedState(TicketMachineContext context)
        {
            _context = context;
        }

        public void SelectTicket()
        {
            Console.WriteLine("Товар уже выбран.");
        }

        public void InsertMoney(int amount)
        {
            Console.WriteLine("Деньги уже внесены.");
        }

        public void DispenseTicket()
        {
            Console.WriteLine("Билет выдан.");
            _context.CurrentState = new TicketDispensedState(_context);
        }

        public void Cancel()
        {
            Console.WriteLine("Покупка отменена. Возврат денег.");
            _context.CurrentState = new TransactionCanceledState(_context);
        }
    }
}
