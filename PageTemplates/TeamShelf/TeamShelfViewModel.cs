using System.Collections.Generic;

namespace DancingGoat.PageTemplates
{
    public class TeamShelfViewModel
    {
        public IEnumerable<DancingGoat.Models.TeamMemberViewModel> TeamMembers { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }

        public IEnumerable<string> Departments { get; set; }
        public string SelectedDepartment { get; set; }
    }
}
