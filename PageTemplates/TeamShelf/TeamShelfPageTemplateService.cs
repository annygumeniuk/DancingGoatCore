using System;
using System.Linq;

using CMS.DocumentEngine.Types.DancingGoatCore;

using DancingGoat.Models;

using Kentico.Content.Web.Mvc;
using Kentico.PageBuilder.Web.Mvc.PageTemplates;

using Microsoft.AspNetCore.Http;

[assembly: RegisterPageTemplate("DancingGoat.TeamShelf", "Team shelf", customViewName: "~/PageTemplates/TeamShelf/_TeamShelf.cshtml", Description = "Displays a paginated list of team members.", IconClass = "icon-l-list-article")]

namespace DancingGoat.PageTemplates
{
    public class TeamShelfPageTemplateService
    {
        private const int PAGE_SIZE = 5;

        private readonly IPageDataContextRetriever pageDataContextRetriever;
        private readonly TeamMemberRepository teamMemberRepository;
        private readonly IPageUrlRetriever pageUrlRetriever;
        private readonly IPageAttachmentUrlRetriever attachmentUrlRetriever;
        private readonly IHttpContextAccessor httpContextAccessor;


        public TeamShelfPageTemplateService(
            IPageDataContextRetriever pageDataContextRetriever,
            TeamMemberRepository teamMemberRepository,
            IPageUrlRetriever pageUrlRetriever,
            IPageAttachmentUrlRetriever attachmentUrlRetriever,
            IHttpContextAccessor httpContextAccessor)
        {
            this.pageDataContextRetriever = pageDataContextRetriever;
            this.teamMemberRepository = teamMemberRepository;
            this.pageUrlRetriever = pageUrlRetriever;
            this.attachmentUrlRetriever = attachmentUrlRetriever;
            this.httpContextAccessor = httpContextAccessor;
        }


        public TeamShelfViewModel GetTemplateModel()
        {
            var shelf = pageDataContextRetriever.Retrieve<TeamShelf>().Page;

            var department = httpContextAccessor.HttpContext.Request.Query["department"].ToString();
            
            var pageParam = httpContextAccessor.HttpContext.Request.Query["page"];
            var currentPage = int.TryParse(pageParam, out int p) ? Math.Max(p, 1) : 1;

            var totalCount = teamMemberRepository.GetTeamMembersCount(shelf.NodeAliasPath, department);
            var totalPages = (int)Math.Ceiling(totalCount / (double)PAGE_SIZE);
            
            var departments = teamMemberRepository.GetDepartments(shelf.NodeAliasPath);
            
            var members = teamMemberRepository.GetTeamMembers(shelf.NodeAliasPath, currentPage, PAGE_SIZE, department);

            return new TeamShelfViewModel
            {
                TeamMembers = members.Select(m => DancingGoat.Models.TeamMemberViewModel.GetViewModel(m, pageUrlRetriever, attachmentUrlRetriever)),
                Departments = departments,
                SelectedDepartment = department,
                CurrentPage = currentPage,
                TotalPages = Math.Max(totalPages, 1)
            };
        }
    }
}
