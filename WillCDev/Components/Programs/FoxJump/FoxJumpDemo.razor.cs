using Microsoft.AspNetCore.Components;
using Shared.Attributes;
using Shared.Models;

namespace WillCDev.Components.Programs.FoxJump
{
    [Program("Fox Jump", "Jump through the clouds with Foxy.", "MSN", false, true, true)]
    partial class FoxJumpDemo : IProgram
    {
        [Parameter]
        public int AppId { get; set; }
        [Parameter]
        public int WindowId { get; set; }
    }
}
