namespace DancingGoat.Components.Widgets.CTAWidget
{
    /// <summary>
    /// View model for the CTA Widget
    /// </summary>
    public class CTAWidgetViewModel
    {
        public string Heading { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public bool ShowButton { get; set; }
        public string ButtonText { get; set; }
        public string ButtonUrl { get; set; }
        public bool OpenInNewTab { get; set; }
        public string Style { get; set; }
    }
}
