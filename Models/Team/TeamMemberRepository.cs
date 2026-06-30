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

        public IEnumerable<TeamMember> GetTeamMembers(string nodeAliasPath, int page, int pageSize, string department = null)
        {
            return pageRetriever.Retrieve<TeamMember>(
                query =>
                {
                    query
                        .Path(nodeAliasPath, PathTypeEnum.Children)
                        .OrderBy("FullName");
                    query.Offset = (page - 1) * pageSize;
                    query.MaxRecords = pageSize;
                    if (!string.IsNullOrEmpty(department))
                    {
                        query.WhereEquals("Department", department);
                    }
                },
                cache => cache
                    .Key($"{nameof(TeamMemberRepository)}|{nameof(GetTeamMembers)}|{nodeAliasPath}|{page}|{pageSize}|{department}")
                    .Dependencies((_, builder) => builder.PagePath(nodeAliasPath, PathTypeEnum.Children)));
        }

        public int GetTeamMembersCount(string nodeAliasPath, string department = null)
        {
            return pageRetriever.Retrieve<TeamMember>(
                query => {
                    query
                    .Path(nodeAliasPath, PathTypeEnum.Children)
                    .Columns("TeamMemberID");
                    if (!string.IsNullOrEmpty(department))
                    {
                        query.WhereEquals("Department", department);
                    }
                },
                cache => cache
                    .Key($"{nameof(TeamMemberRepository)}|{nameof(GetTeamMembersCount)}|{nodeAliasPath}|{department}")
                    // Include path dependency to flush cache when a new child page is created.
                    .Dependencies((_, builder) => builder.PagePath(nodeAliasPath, PathTypeEnum.Children)))
                .Count();
        }

        public IEnumerable<string> GetDepartments(string nodePath)
        {
            return pageRetriever.Retrieve<TeamMember>(
                query =>
                {
                    query
                        .Path(nodePath, PathTypeEnum.Children)
                        .Columns("Department")
                        .WhereNotNull("Department");
                },
                cache => cache
                    .Key($"{nameof(TeamMemberRepository)}|{nameof(GetDepartments)}|{nodePath}")
                    .Dependencies((_, builder) => builder.PagePath(nodePath, PathTypeEnum.Children)))
                .Select(m => m.Fields.Department)
                .Distinct()
                .OrderBy(d => d);
        }
    }
}