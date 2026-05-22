namespace DailyCup.Models
{
    public enum UserRole
    {
        Customer,
        Manager,
        Admin
    }

    public enum OrderStatus
    {
        Pending,
        Preparing,
        Ready,
        Completed,
        Cancelled
    }
}
