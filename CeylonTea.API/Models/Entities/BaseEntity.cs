using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CeylonTea.API.Models.Entities
{
    public abstract class BaseEntity
    {
        public Guid Id {get; set;} = Guid.NewGuid();
        public DateTime CreatedAt {get; set;}
        public DateTime UpdatedAt {get; set;}
        public bool IsDeleted {get; set;} = false;
        public string CreatedById {get; set;} = string.Empty;
        public string UpdatedById {get; set;} = string.Empty;

        //Navigations
        public ApplicationUser? CreatedBy {get; set;}
        public ApplicationUser? UpdatedBy {get; set;}
        
    }
}