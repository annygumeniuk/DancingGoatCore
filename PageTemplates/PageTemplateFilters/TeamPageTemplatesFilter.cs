using System;
using System.Collections.Generic;
using System.Linq;

using CMS.DocumentEngine.Types.DancingGoatCore;

using Kentico.PageBuilder.Web.Mvc.PageTemplates;

namespace DancingGoat.PageTemplates
{
    public class TeamPageTemplatesFilter : IPageTemplateFilter
    {
        public IEnumerable<PageTemplateDefinition> Filter(IEnumerable<PageTemplateDefinition> pageTemplates, PageTemplateFilterContext context)
        {
            if (context.PageType.Equals(TeamMember.CLASS_NAME, StringComparison.InvariantCultureIgnoreCase))
            {
                return pageTemplates.Where(t => GetTeamMemberTemplates().Contains(t.Identifier));
            }

            if (context.PageType.Equals(TeamShelf.CLASS_NAME, StringComparison.InvariantCultureIgnoreCase))
            {
                return pageTemplates.Where(t => GetTeamShelfTemplates().Contains(t.Identifier));
            }

            return pageTemplates.Where(t => !GetTeamMemberTemplates().Contains(t.Identifier) && !GetTeamShelfTemplates().Contains(t.Identifier));
        }

        public IEnumerable<string> GetTeamMemberTemplates() => new[] { "DancingGoat.TeamMember" };

        public IEnumerable<string> GetTeamShelfTemplates() => new[] { "DancingGoat.TeamShelf" };
    }
}
