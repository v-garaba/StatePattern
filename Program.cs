using StatePattern;

Console.WriteLine("--- Booking System Demo (Bad Code) ---");

var booking = new Booking("Alice");

// Normal flow
booking.Submit();
booking.Pay();
booking.DatePassed();

Console.WriteLine("\n--- Edge Cases ---");
var booking2 = new Booking("Bob");
booking2.Pay(); // Should fail
booking2.Submit();
booking2.Cancel();
booking2.Pay(); // Should fail

