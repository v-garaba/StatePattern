namespace StatePattern.States
{
    public interface IBookingState
    {
        void Submit();
        void Pay();
        void Cancel();
        void DatePassed();
    }
}