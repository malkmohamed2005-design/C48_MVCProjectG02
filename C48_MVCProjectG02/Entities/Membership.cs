namespace C48_MVCProjectG02.Entities;

public class Membership : BaseEntity
{
    public int PlanId { get; set; }
    public Plan Plan { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}
