using CeylonTea.API.Models.Enums;

namespace CeylonTea.API.Models.DTOs.Worker;

public class UpdateWorkerRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string ContactNumber { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public Gender Gender { get; set; }
    public JobType JobType { get; set; }
}