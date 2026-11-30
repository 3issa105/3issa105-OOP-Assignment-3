# Part 01 — answers

---

## ShippingCostCalculator

- What was the problem?
  `ShippingCostCalculator.Calculate` used a hard-coded `switch` statement on the carrier name string. Every time the business needed to support a new shipping carrier, `ShippingCostCalculator` itself had to be modified and retested, which violates the Open/Closed Principle (OCP).

- What did you change?
  I introduced an `IShippingCarrier` interface (`Name` and `CalculateCost(decimal weightKg)`), moved each carrier's pricing logic into its own class (`AramexCarrier`, `FedExCarrier`, `DhlCarrier`), and updated `ShippingCostCalculator` to accept a collection of `IShippingCarrier` instances and dispatch via a dictionary lookup. Adding a new carrier now only requires creating a new class implementing `IShippingCarrier`.

---

## OrderProcessor

- What was the problem?
  `OrderProcessor` directly instantiated concrete dependencies (`new SqlOrderRepository()` and `new SmtpEmailSender()`) inside `Process(...)`. This tightly coupled the high-level order processing logic to specific SQL and SMTP implementations, violating the Dependency Inversion Principle (DIP) and making unit testing or swapping implementations impossible without modifying `OrderProcessor`.

- What did you change?
  I extracted `IOrderRepository` and `IEmailSender` interfaces and injected them into `OrderProcessor` through its constructor. `SqlOrderRepository` and `SmtpEmailSender` implement those interfaces, so `OrderProcessor` now depends on abstractions rather than concrete classes.

---

## Notifications

- What was the problem?
  The notification hierarchy relied on deep inheritance (`Notification -> EmailNotification -> UrgentEmailNotification -> UrgentScheduledEmailNotification`, and the same duplicated chain for SMS). Adding a new delivery channel or a new behavior (like urgent or scheduled) caused a combinatorial explosion of subclasses and duplicated formatting logic.

- What did you change?
  I replaced the inheritance tree with composition. I defined `INotificationChannel` (`Deliver(string to, string message, DateTime? sendAt = null)`) implemented by `EmailChannel` and `SmsChannel`, and created a single `Notification` class that composes an `INotificationChannel` alongside `isUrgent` and `sendAt` options. Any channel can now be sent normally, urgently, scheduled, or both without creating extra subclasses.

---

## Proof

- New carrier file(s): `src/BostaCarrier.cs`
- New notification channel file(s): `src/PushNotificationChannel.cs`
- Existing classes left unchanged? (yes/no): yes (only `Program.cs` was updated to wire in `BostaCarrier` and `PushNotificationChannel`)
