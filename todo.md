# Todo List
* **Define State Interface:** Create an interface IBookingState with methods like Submit, Pay, Cancel, etc.
* **Implement Concrete States:** Create classes for each state (NewState, PendingState, etc.) that implement the interface.
* **Refactor Context Class:** Update Booking to use the state objects instead of the enum.
* **Delegate to State:** Make the methods in Booking call the methods on the current state object.
* **Verify Behavior:** Ensure Program.cs still produces the same output.