using CMS.DocumentEngine.Types.DancingGoatCore;

using Kentico.Content.Web.Mvc;

namespace DancingGoat.Models
{
    public class TeamMemberViewModel
    {
        public string FullName { get; set; }
        public string JobTitle { get; set; }
        public string ShortBio { get; set; }
        public string ProfileImagePath { get; set; }
        public string Email { get; set; }
        public string LinkedinUrl { get; set; }
        public string DetailPageUrl { get; set; }

        public static TeamMemberViewModel GetViewModel(TeamMember teamMember, IPageUrlRetriever pageUrlRetriever, IPageAttachmentUrlRetriever attachmentUrlRetriever)
        {
            return new TeamMemberViewModel
            {
                FullName = teamMember.Fields.FullName,
                JobTitle = teamMember.Fields.JobTitle,
                ShortBio = teamMember.Fields.ShortBio,
                ProfileImagePath = teamMember.Fields.ProfileImage == null ? null : attachmentUrlRetriever.Retrieve(teamMember.Fields.ProfileImage).RelativePath,
                Email = teamMember.Fields.Email,
                LinkedinUrl = teamMember.Fields.LinkedinURL,
                DetailPageUrl = pageUrlRetriever.Retrieve(teamMember).RelativePath
            };
        }
    }
}