using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace GymManagementSystem.BLL.ViewModels.MembershipViewModels
{
    public class CreateMembershipViewModel
    {
        [Required(ErrorMessage = "Please select a plan")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a plan")]
        public int PlanId { get; set; }

        [Required(ErrorMessage = "Please select a member")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a member")]
        public int MemberId { get; set; }

        public DateTime? StartDate { get; set; }
    }
}
