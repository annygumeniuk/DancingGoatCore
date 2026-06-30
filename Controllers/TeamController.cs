using CMS.DocumentEngine.Types.DancingGoatCore;

using Kentico.Content.Web.Mvc;
using Kentico.Content.Web.Mvc.Routing;
using Kentico.PageBuilder.Web.Mvc.PageTemplates;

using Microsoft.AspNetCore.Mvc;

[assembly: RegisterPageRoute(TeamShelf.CLASS_NAME, typeof(DancingGoat.Controllers.TeamController))]
[assembly: RegisterPageRoute(TeamMember.CLASS_NAME, typeof(DancingGoat.Controllers.TeamController), ActionName = "Detail")]

namespace DancingGoat.Controllers
{
    public class TeamController : Controller
    {
        private readonly IPageDataContextRetriever dataContextRetriever;

        public TeamController(IPageDataContextRetriever dataContextRetriever)
        {
            this.dataContextRetriever = dataContextRetriever;
        }

        public IActionResult Index()
        {
            var page = dataContextRetriever.Retrieve<TeamShelf>().Page;
            return new TemplateResult(page);
        }

        public IActionResult Detail()
        {
            var page = dataContextRetriever.Retrieve<TeamMember>().Page;
            return new TemplateResult(page);
        }
    }
}
