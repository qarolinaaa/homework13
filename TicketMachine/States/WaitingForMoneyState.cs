namespace TicketMachine.States
{
    public class WaitingForMoneyState : IState
    {
        private TicketMachineContext _context;

        public WaitingForMoneyState(TicketMachineContext context)
        {
            _context = context;
        }

        public void SelectTicket()
        {
            Console.WriteLine("Билет уже выбран. Внесите деньги.");
        }

        public void InsertMoney(int amount)
        {
            Console.WriteLine($"Внесено денег: {amount}. Переход к выдаче билета.");
            _context.CurrentState = new MoneyReceivedState(_context);
        }

        public void DispenseTicket()
        {
            Console.WriteLine("Недостаточно денег.");
        }

        public void Cancel()
        {
            Console.WriteLine("Покупка отменена.");
            _context.CurrentState = new TransactionCanceledState(_context);
        }
    }
}
