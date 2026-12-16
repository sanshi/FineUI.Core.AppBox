using System;
using System.Threading.Tasks;
using FineUI.Core;
using Microsoft.AspNetCore.Http;

namespace FineUI.Core.AppBox
{
    // 标在回发事件上，例如 [CheckPower("CoreRoleDelete")]。浏览角色列表的权限不能代替删除权限。
    public partial class CheckPowerAttribute : RazorFormsEventAuthorizeAttribute
    {
        /// <summary>事件执行前检查当前账号。操作权限不能沿用页面对空名称的兼容规则。</summary>
        public override Task<bool> AuthorizeAsync(HttpContext context)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(Name);
            bool allowed = context.User.Identity?.IsAuthenticated == true
                && PageBase.CheckPower(context, Name);
            return Task.FromResult(allowed);
        }
    }
}
