namespace StatePattern.States
{
    public class ConfirmedBookingState(Booking booking) : IBookingState
    {
        private readonly Booking _booking = booking;
        public void Cancel()
        {
            Console.WriteLine("Booking cancelled. Refund initiated.");
            _booking.SetState(new ClosedBookingState(_booking));
        }

        public void DatePassed()
        {
            Console.WriteLine("Event happened. Booking closed.");
            _booking.SetState(new ClosedBookingState(_booking));
        }

        public void Pay()
        {
            Console.WriteLine("Booking is already paid and confirmed.");
        }

        public void Submit()
        {
            Console.WriteLine("Booking is already confirmed. Cannot submit again.");
        }
    }
}