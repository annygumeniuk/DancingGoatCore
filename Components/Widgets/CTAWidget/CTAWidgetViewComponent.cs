using CMS.MediaLibrary;
using CMS.SiteProvider;
using Kentico.Content.Web.Mvc;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using System.Linq;

namespace DancingGoat.Components.Widgets.CTAWidget
{
    public class CTAWidgetViewComponent : ViewComponent
    {
        public const string IDENTIFIER = "DancingGoat.General.CTAWidget";

        private readonly IMediaFileUrlRetriever mediaFileUrlRetriever;
        private readonly IMediaFileInfoProvider mediaFileInfoProvider;

        public CTAWidgetViewComponent(
            IMediaFileUrlRetriever mediaFileUrlRetriever,
            IMediaFileInfoProvider mediaFileInfoProvider)
        {
            this.mediaFileUrlRetriever = mediaFileUrlRetriever;
            this.mediaFileInfoProvider = mediaFileInfoProvider;
        }

        public ViewViewComponentResult Invoke(CTAWidgetProperties properties)
        {
            string imageUrl = null;

            if (properties.Image != null && properties.Image.Any())
            {
                var imageItem = properties.Image.First();
                var mediaFile = mediaFileInfoProvider.Get(imageItem.FileGuid, SiteContext.CurrentSiteID);
                if (mediaFile != null)
                {
                    imageUrl = mediaFileUrlRetriever.Retrieve(mediaFile).RelativePath;
                }
            }

            var model = new CTAWidgetViewModel
            {
                Heading = properties.Heading,
                Description = properties.Description,
                ImageUrl = imageUrl,
                ShowButton = properties.ShowButton,
                ButtonText = properties.ButtonText,
                ButtonUrl = properties.ButtonUrl,
                OpenInNewTab = properties.OpenInNewTab,
                Style = properties.Style ?? "primary"
            };

            return View("~/Components/Widgets/CTAWidget/_CTAWidget.cshtml", model);
        }
    }
}
