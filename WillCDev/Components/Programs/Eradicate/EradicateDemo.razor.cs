using Microsoft.AspNetCore.Components;
using Shared.Attributes;
using Shared.Models;

namespace WillCDev.Components.Programs.Eradicate
{
    [Program("Eradicate", "Top down zombie survival.", "Spider Solitaire", false, true, true)]
    partial class EradicateDemo : IProgram
    {
        [Parameter]
        public int AppId { get; set; }
        [Parameter]
        public int WindowId { get; set; }
    }
}
