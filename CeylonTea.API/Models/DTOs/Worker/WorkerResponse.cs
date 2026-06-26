using CeylonTea.API.Models.Enums;

namespace CeylonTea.API.Models.DTOs.Worker;

public class WorkerResponse
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}";
    public string Nic { get; set; } = string.Empty;
    public string ContactNumber { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
    public string JobType { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public DateTime JoinedDate { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}