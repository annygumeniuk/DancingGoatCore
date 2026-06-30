using System.Collections.Generic;
using System.Linq;

using CMS.DocumentEngine;
using CMS.DocumentEngine.Types.DancingGoatCore;

using Kentico.Content.Web.Mvc;

namespace DancingGoat.Models
{
    public class TeamMemberRepository
    {
        private readonly IPageRetriever pageRetriever;

        public TeamMemberRepository(IPageRetriever pageRetriever)
        {
            this.pageRetriever = pageRetriever;
        }

        public IEnumerable<TeamMember> GetTeamMembers(string nodeAliasPath, int page, int pageSize)
        {
            return pageRetriever.Retrieve<TeamMember>(
                query =>
                {
                    query
                        .Path(nodeAliasPath, PathTypeEnum.Children)
                        .OrderBy("FullName");
                    query.Offset = (page - 1) * pageSize;
                    query.MaxRecords = pageSize;
                },
                cache => cache
                    .Key($"{nameof(TeamMemberRepository)}|{nameof(GetTeamMembers)}|{nodeAliasPath}|{page}|{pageSize}")
                    .Dependencies((_, builder) => builder.PagePath(nodeAliasPath, PathTypeEnum.Children)));
        }

        public int GetTeamMembersCount(string nodeAliasPath)
        {
            return pageRetriever.Retrieve<TeamMember>(
                query => {
                    query
                    .Path(nodeAliasPath, PathTypeEnum.Children)
                    .Columns("TeamMemberID");
                },
                cache => cache
                    .Key($"{nameof(TeamMemberRepository)}|{nameof(GetTeamMembersCount)}|{nodeAliasPath}")
                    // Include path dependency to flush cache when a new child page is created.
                    .Dependencies((_, builder) => builder.PagePath(nodeAliasPath, PathTypeEnum.Children)))
                .Count();
        }
    }
}