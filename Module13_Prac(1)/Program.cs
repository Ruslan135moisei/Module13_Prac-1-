using System;
interface IOrderState
{
    void SelectCar(OrderContext ctx);
    void Confirm(OrderContext ctx);
    void DriverArrived(OrderContext ctx);
    void StartTrip(OrderContext ctx);
    void CompleteTrip(OrderContext ctx);
    void Cancel(OrderContext ctx);
    void HandleDriverDelay(OrderContext ctx);
    void HandlePaymentProblem(OrderContext ctx);
}

class OrderContext
{
    public IOrderState State { get; set; }
    public OrderContext(IOrderState s) { State = s; }
    public void SelectCar() => State.SelectCar(this);
    public void Confirm() => State.Confirm(this);
    public void DriverArrived() => State.DriverArrived(this);
    public void StartTrip() => State.StartTrip(this);
    public void CompleteTrip() => State.CompleteTrip(this);
    public void Cancel() => State.Cancel(this);
    public void Delay() => State.HandleDriverDelay(this);
    public void PaymentProblem() => State.HandlePaymentProblem(this);
}

class IdleState : IOrderState
{
    public void SelectCar(OrderContext ctx) { ctx.State = new CarSelectedState(); Console.WriteLine("Car selected."); }
    public void Confirm(OrderContext ctx) { Console.WriteLine("No car selected."); }
    public void DriverArrived(OrderContext ctx) { Console.WriteLine("No order."); }
    public void StartTrip(OrderContext ctx) { Console.WriteLine("No trip."); }
    public void CompleteTrip(OrderContext ctx) { Console.WriteLine("No trip."); }
    public void Cancel(OrderContext ctx) { Console.WriteLine("Nothing to cancel."); }
    public void HandleDriverDelay(OrderContext ctx) { Console.WriteLine("No driver."); }
    public void HandlePaymentProblem(OrderContext ctx) { Console.WriteLine("No payment."); }
}

class CarSelectedState : IOrderState
{
    public void SelectCar(OrderContext ctx) { Console.WriteLine("Already selected."); }
    public void Confirm(OrderContext ctx) { ctx.State = new OrderConfirmedState(); Console.WriteLine("Order confirmed. Looking for driver."); }
    public void DriverArrived(OrderContext ctx) { Console.WriteLine("Driver not assigned yet."); }
    public void StartTrip(OrderContext ctx) { Console.WriteLine("Trip cannot start before driver arrives."); }
    public void CompleteTrip(OrderContext ctx) { Console.WriteLine("Trip not started."); }
    public void Cancel(OrderContext ctx) { ctx.State = new TripCancelledState(); Console.WriteLine("Order cancelled."); }
    public void HandleDriverDelay(OrderContext ctx) { Console.WriteLine("No driver yet."); }
    public void HandlePaymentProblem(OrderContext ctx) { Console.WriteLine("No payment."); }
}

class OrderConfirmedState : IOrderState
{
    public void SelectCar(OrderContext ctx) { Console.WriteLine("Already selected."); }
    public void Confirm(OrderContext ctx) { Console.WriteLine("Already confirmed."); }
    public void DriverArrived(OrderContext ctx) { ctx.State = new CarArrivedState(); Console.WriteLine("Driver arrived."); }
    public void StartTrip(OrderContext ctx) { Console.WriteLine("Wait for driver arrival."); }
    public void CompleteTrip(OrderContext ctx) { Console.WriteLine("Trip not started."); }
    public void Cancel(OrderContext ctx) { ctx.State = new TripCancelledState(); Console.WriteLine("Order cancelled before trip start."); }
    public void HandleDriverDelay(OrderContext ctx) { Console.WriteLine("Driver delayed, retrying assignment."); }
    public void HandlePaymentProblem(OrderContext ctx) { Console.WriteLine("Payment problem reported."); }
}

class CarArrivedState : IOrderState
{
    public void SelectCar(OrderContext ctx) { Console.WriteLine("Already selected."); }
    public void Confirm(OrderContext ctx) { Console.WriteLine("Already confirmed."); }
    public void DriverArrived(OrderContext ctx) { Console.WriteLine("Already here."); }
    public void StartTrip(OrderContext ctx) { ctx.State = new InTripState(); Console.WriteLine("Trip started."); }
    public void CompleteTrip(OrderContext ctx) { Console.WriteLine("Trip not started."); }
    public void Cancel(OrderContext ctx) { ctx.State = new TripCancelledState(); Console.WriteLine("Order cancelled after arrival."); }
    public void HandleDriverDelay(OrderContext ctx) { Console.WriteLine("Driver waiting."); }
    public void HandlePaymentProblem(OrderContext ctx) { Console.WriteLine("Payment problem."); }
}

class InTripState : IOrderState
{
    public void SelectCar(OrderContext ctx) { Console.WriteLine("Trip in progress."); }
    public void Confirm(OrderContext ctx) { Console.WriteLine("Trip in progress."); }
    public void DriverArrived(OrderContext ctx) { Console.WriteLine("Already in trip."); }
    public void StartTrip(OrderContext ctx) { Console.WriteLine("Already started."); }
    public void CompleteTrip(OrderContext ctx) { ctx.State = new TripCompletedState(); Console.WriteLine("Trip completed. Awaiting payment."); }
    public void Cancel(OrderContext ctx) { ctx.State = new TripCancelledState(); Console.WriteLine("Trip cancelled mid-way."); }
    public void HandleDriverDelay(OrderContext ctx) { Console.WriteLine("In trip delay handled."); }
    public void HandlePaymentProblem(OrderContext ctx) { Console.WriteLine("Handle payment after trip."); }
}

class TripCompletedState : IOrderState
{
    public void SelectCar(OrderContext ctx) { Console.WriteLine("Trip done."); }
    public void Confirm(OrderContext ctx) { Console.WriteLine("Trip done."); }
    public void DriverArrived(OrderContext ctx) { Console.WriteLine("Trip done."); }
    public void StartTrip(OrderContext ctx) { Console.WriteLine("Trip done."); }
    public void CompleteTrip(OrderContext ctx) { Console.WriteLine("Already completed."); }
    public void Cancel(OrderContext ctx) { Console.WriteLine("Cannot cancel after completion."); }
    public void HandleDriverDelay(OrderContext ctx) { Console.WriteLine("Irrelevant."); }
    public void HandlePaymentProblem(OrderContext ctx) { Console.WriteLine("Payment issue must be resolved."); }
}

class TripCancelledState : IOrderState
{
    public void SelectCar(OrderContext ctx) { Console.WriteLine("Order cancelled."); }
    public void Confirm(OrderContext ctx) { Console.WriteLine("Order cancelled."); }
    public void DriverArrived(OrderContext ctx) { Console.WriteLine("Order cancelled."); }
    public void StartTrip(OrderContext ctx) { Console.WriteLine("Order cancelled."); }
    public void CompleteTrip(OrderContext ctx) { Console.WriteLine("Order cancelled."); }
    public void Cancel(OrderContext ctx) { Console.WriteLine("Already cancelled."); }
    public void HandleDriverDelay(OrderContext ctx) { Console.WriteLine("Order cancelled."); }
    public void HandlePaymentProblem(OrderContext ctx) { Console.WriteLine("Order cancelled."); }
}

class Program
{
    static void Main()
    {
        var ctx = new OrderContext(new IdleState());
        Console.WriteLine("Commands: select confirm arrive start complete cancel delay payprob exit");
        while (true)
        {
            Console.Write("> ");
            var cmd = Console.ReadLine();
            if (cmd == "exit") break;
            switch (cmd)
            {
                case "select": ctx.SelectCar(); break;
                case "confirm": ctx.Confirm(); break;
                case "arrive": ctx.DriverArrived(); break;
                case "start": ctx.StartTrip(); break;
                case "complete": ctx.CompleteTrip(); break;
                case "cancel": ctx.Cancel(); break;
                case "delay": ctx.Delay(); break;
                case "payprob": ctx.PaymentProblem(); break;
                default: Console.WriteLine("Unknown"); break;
            }
        }
    }
}