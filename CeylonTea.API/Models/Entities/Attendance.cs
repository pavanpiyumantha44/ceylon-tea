using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CeylonTea.API.Models.Enums;

namespace CeylonTea.API.Models.Entities
{
    public class Attendance : BaseEntity
    {
        public DateTime StartedAt {get; set;} = DateTime.UtcNow;
        public DateTime? EndedAt {get; set;}
        public int WorkedTime {get; set;} = 0;
        public AttendanceStatus Status {get; set;} = AttendanceStatus.Present;
        public DateOnly WorkDate {get; set;} = DateOnly.FromDateTime(DateTime.Today);
        public Guid MarkedBy {get; set;}
    }
}