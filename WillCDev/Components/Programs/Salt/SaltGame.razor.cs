using Microsoft.AspNetCore.Components;
using Shared.Attributes;
using Shared.Models;

namespace WillCDev.Components.Programs.Salt
{
    [ShrinkWindow]
    [Program("Salt Game", iconName: "Registry Editor")]
    public partial class SaltGame : IProgram
    {
        [Parameter]
        public int AppId { get; set; }

        [Parameter]
        public int WindowId { get; set; }
    }
}