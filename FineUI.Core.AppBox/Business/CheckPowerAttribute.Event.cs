using System;
using System.Threading.Tasks;
using FineUI.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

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

        public override Task<ClientCommand> OnAuthorizationFailedAsync(EventAuthorizationFailedContext context)
        {
            // 单条和批量删除共用权限，记录被拒绝的实际入口。浏览器仍只看到统一的无权提示。
            var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<CheckPowerAttribute>>();
            logger.LogWarning("拒绝操作，权限 {Power}，事件 {Page}.{Method}",
                Name, context.PageType.Name, context.HandlerMethod.Name);
            return base.OnAuthorizationFailedAsync(context);
        }
    }
}
