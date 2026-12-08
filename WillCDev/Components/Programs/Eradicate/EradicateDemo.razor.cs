using Microsoft.AspNetCore.Components;
using Shared.Attributes;
using Shared.Models;

namespace WillCDev.Components.Programs.Eradicate
{
    [ShrinkWindow]
    [Program("Eradicate", "Top down zombie survival.", "Spider Solitaire")]
    partial class EradicateDemo : IProgram
    {
        [Parameter]
        public int AppId { get; set; }
        [Parameter]
        public int WindowId { get; set; }
    }
}
