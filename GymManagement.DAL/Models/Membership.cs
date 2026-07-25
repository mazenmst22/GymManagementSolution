using GymManagement.Models;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.DAL.Models
{
    public class Membership : BaseEntity
    {
        public Member Member { get; set; }
        public Plan Plan { get; set; }
        public int MemberId { get; set; }
        public int PlanId { get; set; }

        public DateTime EndDate { get; set; }
        [NotMapped]
        public  bool IsActive => DateTime.UtcNow < EndDate;
        public string Status => EndDate > DateTime.UtcNow? "Active" : "Expired";
    }
}
