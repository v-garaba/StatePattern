namespace StatePattern.States
{
    public sealed class ClosedBookingState(Booking booking) : IBookingState
    {
        private readonly Booking _booking = booking;
        public void Submit()
        {
            Console.WriteLine("Booking is closed. Cannot submit.");
        }

        public void Pay()
        {
            Console.WriteLine("Booking is closed. Cannot pay.");
        }

        public void Cancel()
        {
            Console.WriteLine("Booking is already closed.");
        }

        public void DatePassed()
        {
            Console.WriteLine("Booking is closed. Date has already passed.");
        }
    }
}