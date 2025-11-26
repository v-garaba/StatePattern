namespace StatePattern.States
{
    public class PendingBookingState(Booking booking) : IBookingState
    {
        private readonly Booking _booking = booking;
        public void Cancel()
        {
            Console.WriteLine("Booking cancelled.");
            _booking.SetState(new ClosedBookingState(_booking));
        }

        public void DatePassed()
        {
            Console.WriteLine("Booking expired due to non-payment.");
            _booking.SetState(new ClosedBookingState(_booking));
        }

        public void Pay()
        {
            Console.WriteLine($"Payment received for {_booking.PassengerName}. Booking confirmed.");
            _booking.SetState(new ConfirmedBookingState(_booking));
        }

        public void Submit()
        {
            Console.WriteLine("Booking is already pending.");
        }
    }
}