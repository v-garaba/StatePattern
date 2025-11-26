using System;

namespace StatePattern
{
    public enum BookingState
    {
        New,
        Pending,
        Confirmed,
        Closed
    }

    public class Booking
    {
        public BookingState State { get; private set; }
        private string _passengerName;

        public Booking(string passengerName)
        {
            _passengerName = passengerName;
            State = BookingState.New;
        }

        public void Submit()
        {
            if (State == BookingState.New)
            {
                State = BookingState.Pending;
                Console.WriteLine($"Booking for {_passengerName} submitted. Waiting for payment.");
            }
            else if (State == BookingState.Pending)
            {
                Console.WriteLine("Booking is already pending.");
            }
            else if (State == BookingState.Confirmed)
            {
                Console.WriteLine("Booking is already confirmed. Cannot submit again.");
            }
            else if (State == BookingState.Closed)
            {
                Console.WriteLine("Booking is closed. Cannot submit.");
            }
        }

        public void Pay()
        {
            if (State == BookingState.New)
            {
                Console.WriteLine("You must submit the booking before paying.");
            }
            else if (State == BookingState.Pending)
            {
                State = BookingState.Confirmed;
                Console.WriteLine($"Payment received for {_passengerName}. Booking confirmed.");
            }
            else if (State == BookingState.Confirmed)
            {
                Console.WriteLine("Booking is already paid and confirmed.");
            }
            else if (State == BookingState.Closed)
            {
                Console.WriteLine("Booking is closed. Cannot pay.");
            }
        }

        public void Cancel()
        {
            if (State == BookingState.New)
            {
                State = BookingState.Closed;
                Console.WriteLine("Booking cancelled.");
            }
            else if (State == BookingState.Pending)
            {
                State = BookingState.Closed;
                Console.WriteLine("Booking cancelled.");
            }
            else if (State == BookingState.Confirmed)
            {
                State = BookingState.Closed;
                Console.WriteLine("Booking cancelled. Refund initiated.");
            }
            else if (State == BookingState.Closed)
            {
                Console.WriteLine("Booking is already closed.");
            }
        }

        public void DatePassed()
        {
            if (State == BookingState.New)
            {
                State = BookingState.Closed;
                Console.WriteLine("Booking expired.");
            }
            else if (State == BookingState.Pending)
            {
                State = BookingState.Closed;
                Console.WriteLine("Booking expired due to non-payment.");
            }
            else if (State == BookingState.Confirmed)
            {
                State = BookingState.Closed;
                Console.WriteLine("Event happened. Booking closed.");
            }
            else if (State == BookingState.Closed)
            {
                Console.WriteLine("Booking is already closed.");
            }
        }
    }
}
