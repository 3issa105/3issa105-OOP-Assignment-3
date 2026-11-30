# Part 02 — answers

---

## Reports

- What was the problem?
  `CsvReportExporter`, `JsonReportExporter`, and `TextReportExporter` duplicated the exact same `Export`, `Load`, `Validate`, and `Save` methods across all three classes. Only the `Format` step differed, so any change to the export pipeline or validation logic had to be repeated in three places.

- What did you change?
  I applied the Template Method pattern by introducing an `abstract` base class `ReportExporter` that defines the fixed `Export(string path)` workflow (`Load` -> `Validate` -> `Format` -> `Save`) and provides shared implementations for `Load`, `Validate`, and `Save`, leaving `Format` as `protected abstract`. Each exporter now inherits from `ReportExporter` and overrides only `Format`.

- Why did you choose that approach?
  An `abstract` class is a better fit than an interface here because the Template Method pattern relies on locking down the shared algorithm skeleton (`Export`) in one place while providing concrete shared steps (`Load`, `Validate`, `Save`) and `protected` hooks (`Format`) that subclasses cannot reorder or accidentally bypass. An interface only defines a contract; even with default interface methods, it cannot hold shared instance state cleanly or enforce `protected` template steps that callers should not invoke directly.

---

## Enrollment

- What was the problem?
  `Program.cs` was directly responsible for instantiating four separate subsystem services (`PaymentGateway`, `SeatInventory`, `InvoiceGenerator`, `EmailService`) and orchestrating them in the exact required sequence, including passing the generated `invoiceId` from `InvoiceGenerator` into `EmailService`. Any other caller needing to enroll a student would duplicate that orchestration and risk calling steps out of order.

- What did you change?
  I left `Services.cs` untouched and introduced `EnrollmentFacade` in `Enrollment/EnrollmentFacade.cs`, exposing a single `Enroll(string studentId, string courseId, decimal amount)` method. `Program.cs` now calls `enrollment.Enroll("S100", "CS201", 1500m)` without referencing any of the four underlying services.

- Why did you choose that approach?
  The Facade pattern gives callers a single high-level entry point for a multi-step workflow while keeping the underlying services decoupled and unchanged. The caller no longer needs to know which four services participate in enrollment, how to instantiate them, in what order they must execute (charge before reserving, generate invoice before sending confirmation email), or how intermediate data like `invoiceId` flows between them.
