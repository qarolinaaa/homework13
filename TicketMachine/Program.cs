using System;
using TicketMachine.States;

namespace TicketMachine
{
    class Program
    {
        static void Main(string[] args)
        {
            var machine = new TicketMachineContext();

            Console.WriteLine("Автомат продажи билетов\n");

            machine.SelectTicket();
            machine.InsertMoney(500);
            machine.DispenseTicket();

            Console.WriteLine("\n--- Симуляция отмены ---\n");

            machine.SelectTicket();
            machine.Cancel();
        }
    }
}
