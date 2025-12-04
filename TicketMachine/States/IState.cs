namespace TicketMachine.States
{
    public interface IState
    {
        void SelectTicket();
        void InsertMoney(int amount);
        void DispenseTicket();
        void Cancel();
    }
}
