using Microsoft.AspNetCore.Components;
using Shared.Attributes;
using Shared.Models;

namespace WillCDev.Components.Programs.AboutMe
{
    [ShrinkWindow]
    [Program("About Me", iconName: "Fax Sender Information")]
    public partial class AboutMe : IProgram
    {
        [Parameter]
        public int AppId { get; set; }

        [Parameter]
        public int WindowId { get; set; }
    }
}