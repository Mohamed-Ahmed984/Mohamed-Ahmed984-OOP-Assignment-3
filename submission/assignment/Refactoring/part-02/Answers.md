# Part 02

## Reports
The three exporters repeated the same steps. ReportExporter.Export loads, validates, formats and saves in a fixed order. Only Format changes. An abstract class shares the actual workflow and private helpers while requiring a protected override. A simple interface would only specify the public contract.

## Enrollment
The caller had to create four services, order their calls and pass the invoice ID into the email. EnrollmentFacade.Enroll hides those details behind one call. Changes to that sequence now stay in the facade.
