namespace StatePattern.States
{
    public class NewBookingState(Booking booking) : IBookingState
    {
        private readonly Booking _booking = booking;
        public void Cancel()
        {
            Console.WriteLine("Booking cancelled.");
            _booking.SetState(new ClosedBookingState(_booking));
        }

        public void DatePassed()
        {
            Console.WriteLine("Booking expired.");
            _booking.SetState(new ClosedBookingState(_booking));
        }

        public void Pay()
        {
            Console.WriteLine("You must submit the booking before paying.");
        }

        public void Submit()
        {
            Console.WriteLine($"Booking for {_booking.PassengerName} submitted. Waiting for payment.");
            _booking.SetState(new PendingBookingState(_booking));
        }
    }
}