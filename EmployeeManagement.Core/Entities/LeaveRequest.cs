namespace EmployeeManagement.Core.Entities
{
    public class LeaveRequest
    {
        public int LeaveRequestId { get; set; }

        public int EmployeeId { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string Reason { get; set; } = string.Empty;

        public string Status { get; set; } = "Pending";

        public DateTime AppliedOn { get; set; }

        // Navigation Property
        public Employee? Employee { get; set; }
    }
}