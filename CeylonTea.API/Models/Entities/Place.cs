using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CeylonTea.API.Models.Entities
{
    public class Place : BaseEntity
    {
        public string Description {get; set;} = string.Empty;
        public decimal Size {get; set;}
    }
}