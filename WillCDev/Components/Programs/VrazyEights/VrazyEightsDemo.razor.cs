using Microsoft.AspNetCore.Components;
using Shared.Attributes;
using Shared.Models;

namespace WillCDev.Components.Programs.VrazyEights
{
    [ShrinkWindow]
    [Program("Vrazy Eights", "Crazy eights with a twist.", "Connection Manager")]
    partial class VrazyEightsDemo : IProgram
    {
        [Parameter]
        public int AppId { get; set; }
        [Parameter]
        public int WindowId { get; set; }
    }
}
