namespace RefactoringLab.Part02.Enrollment;

public class EnrollmentFacade
{
    public void Enroll(string studentId, string courseId, decimal amount)
    {
        new PaymentGateway().Charge(studentId, amount);
        new SeatInventory().Reserve(courseId, studentId);
        var invoiceId = new InvoiceGenerator().Create(studentId, amount);
        new EmailService().Send(studentId, "Enrollment confirmed", $"Invoice {invoiceId} for {courseId}");
    }
}
