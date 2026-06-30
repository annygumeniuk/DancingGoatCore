using CMS.DocumentEngine.Types.DancingGoatCore;

using Kentico.Content.Web.Mvc;
using Kentico.PageBuilder.Web.Mvc.PageTemplates;

[assembly: RegisterPageTemplate("DancingGoat.TeamMember", "Team member", customViewName: "~/PageTemplates/TeamMember/_TeamMember.cshtml", Description = "Displays a team member detail.", IconClass = "icon-l-user")]

namespace DancingGoat.PageTemplates
{
    public class TeamMemberPageTemplateService
    {
        private readonly IPageDataContextRetriever pageDataContextRetriever;
        private readonly IPageUrlRetriever pageUrlRetriever;
        private readonly IPageAttachmentUrlRetriever attachmentUrlRetriever;

        public TeamMemberPageTemplateService(IPageDataContextRetriever pageDataContextRetriever, IPageUrlRetriever pageUrlRetriever, IPageAttachmentUrlRetriever attachmentUrlRetriever)
        {
            this.pageDataContextRetriever = pageDataContextRetriever;
            this.pageUrlRetriever = pageUrlRetriever;
            this.attachmentUrlRetriever = attachmentUrlRetriever;   
        }

        public TeamMemberViewModel GetTemplateModel()
        {
            var teamMember = pageDataContextRetriever.Retrieve<TeamMember>().Page;
            return TeamMemberViewModel.GetViewModel(teamMember, pageUrlRetriever, attachmentUrlRetriever);
        }
    }
}