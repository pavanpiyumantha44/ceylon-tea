using CeylonTea.API.Models.Enums;

namespace CeylonTea.API.Models.Entities
{
    public class Person : BaseEntity
    {
        public string FirstName {get; set;} = string.Empty;
        public string LastName {get; set;} = string.Empty;
        public string Nic {get; set;} = string.Empty;
        public string Phone {get; set;} = string.Empty;
        public string Address {get; set;} = string.Empty;
        public Gender Gender {get; set;}
        public DateTime DateOfBirth {get; set;}
        
    }
}