using System;
using StatePattern.States;

namespace StatePattern
{
    public class Booking
    {
        private IBookingState _currentState;
        public Booking(string passengerName)
        {
            PassengerName = passengerName;
            _currentState = new NewBookingState(this);
        }

        public string PassengerName { get; init; }

        public void Submit() => _currentState.Submit();

        public void Pay() => _currentState.Pay();

        public void Cancel() => _currentState.Cancel();

        public void DatePassed() => _currentState.DatePassed();

        internal void SetState(IBookingState state)
        {
            _currentState = state;
        }
    }
}
