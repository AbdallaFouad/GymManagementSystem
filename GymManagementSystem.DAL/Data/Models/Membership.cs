using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace GymManagementSystem.DAL.Data.Models
{
    public class Membership : BaseEntity
    {
        #region Relationships
        public Member Member { get; set; } = default!;
        public int MemberId { get; set; }

        public Plan Plan { get; set; } = default!;
        public int PlanId { get; set; }
        #endregion
        public DateTime EndDate { get; set; }

        [NotMapped]
        public string Status => EndDate > DateTime.Now ? "Active" : "Expired";
        [NotMapped]
        public bool IsActive => EndDate > DateTime.Now;

    }
}
