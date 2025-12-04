namespace TicketMachine.States
{
    public class IdleState : IState
    {
        private TicketMachineContext _context;

        public IdleState(TicketMachineContext context)
        {
            _context = context;
        }

        public void SelectTicket()
        {
            Console.WriteLine("Билет выбран. Ожидание внесения денег.");
            _context.CurrentState = new WaitingForMoneyState(_context);
        }

        public void InsertMoney(int amount)
        {
            Console.WriteLine("Нельзя внести деньги без выбора билета.");
        }

        public void DispenseTicket()
        {
            Console.WriteLine("Выберите билет.");
        }

        public void Cancel()
        {
            Console.WriteLine("Нет активной транзакции.");
        }
    }
}
