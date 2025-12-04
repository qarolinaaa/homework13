using TicketMachine.States;

namespace TicketMachine
{
    public class TicketMachineContext
    {
        public IState CurrentState { get; set; }

        public TicketMachineContext()
        {
            CurrentState = new IdleState(this);
        }

        public void SelectTicket() => CurrentState.SelectTicket();
        public void InsertMoney(int amount) => CurrentState.InsertMoney(amount);
        public void DispenseTicket() => CurrentState.DispenseTicket();
        public void Cancel() => CurrentState.Cancel();
    }
}
