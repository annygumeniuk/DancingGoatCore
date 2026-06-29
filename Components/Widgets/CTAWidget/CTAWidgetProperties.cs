using Kentico.Components.Web.Mvc.FormComponents;
using Kentico.Forms.Web.Mvc;
using Kentico.PageBuilder.Web.Mvc;
using System.Collections.Generic;

namespace DancingGoat.Components.Widgets.CTAWidget
{
    public class CTAWidgetProperties : IWidgetProperties
    {
        public const string MEDIA_LIBRARY_NAME = "Graphics";

        [EditingComponent(TextInputComponent.IDENTIFIER, Order = 0, Label = "Heading")]
        public string Heading { get; set; }

        [EditingComponent(TextInputComponent.IDENTIFIER, Order = 1, Label = "Description")]
        public string Description { get; set; }

        [EditingComponent(MediaFilesSelector.IDENTIFIER, Label = "Image", Order = 2)]
        [EditingComponentProperty(nameof(MediaFilesSelectorProperties.LibraryName), MEDIA_LIBRARY_NAME)]
        [EditingComponentProperty(nameof(MediaFilesSelectorProperties.MaxFilesLimit), 1)]
        [EditingComponentProperty(nameof(MediaFilesSelectorProperties.AllowedExtensions), ".gif;.png;.jpg;.jpeg;.svg;.webp")]
        public IEnumerable<MediaFilesSelectorItem> Image { get; set; } = new List<MediaFilesSelectorItem>();

        [EditingComponent(CheckBoxComponent.IDENTIFIER, Order = 3, Label = "Show button")]
        public bool ShowButton { get; set; } = true;

        [EditingComponent(TextInputComponent.IDENTIFIER, Order = 4, Label = "Button text")]
        [VisibilityCondition(nameof(ShowButton), ComparisonTypeEnum.IsTrue)]
        public string ButtonText { get; set; }

        [EditingComponent(TextInputComponent.IDENTIFIER, Order = 5, Label = "Button URL")]
        [VisibilityCondition(nameof(ShowButton), ComparisonTypeEnum.IsTrue)]
        public string ButtonUrl { get; set; }

        [EditingComponent(CheckBoxComponent.IDENTIFIER, Order = 6, Label = "Open in a new tab")]
        [VisibilityCondition(nameof(ShowButton), ComparisonTypeEnum.IsTrue)]
        public bool OpenInNewTab { get; set; }

        [EditingComponent(DropDownComponent.IDENTIFIER, Order = 7, Label = "Style")]
        [EditingComponentProperty(nameof(DropDownProperties.DataSource), "primary;Primary\r\nsecondary;Secondary")]
        public string Style { get; set; } = "primary";
    }
}
