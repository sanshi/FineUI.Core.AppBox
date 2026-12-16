using System;
using System.Threading.Tasks;
using FineUI.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace FineUI.Core.AppBox
{
    // 标在页面模型类上，例如 [CheckPower("CoreRoleView")]。首屏和回发都要先通过页面访问检查。
    public partial class CheckPowerAttribute : IAsyncPageFilter, IOrderedFilter
    {
        /// <summary>
        /// 过滤器执行顺序：负数让它排在框架注册的全局过滤器（默认顺序 0）之前。
        ///
        /// 过滤器先按 Order 升序排，Order 相同才按作用域（全局 → 页面 → 处理器方法）排。
        /// 不指定 Order 的话，标在页面模型类上的过滤器排在全局过滤器的里层；
        /// 里层短路只能让外层的 next() 提前返回，外层在 next() 之后要做的事照做。
        /// 排到最外层，校验不通过时整条页面流水线一步都不走——控件状态不恢复、Page_Load
        /// 与控件事件都不执行。取 -10000 而不是最小值，是给将来可能更靠前的过滤器留出余地。
        /// </summary>
        public int Order => -10000;

        /// <summary>
        /// 处理器方法选定阶段：本过滤器不需要在此做事
        /// </summary>
        public Task OnPageHandlerSelectionAsync(PageHandlerSelectedContext context)
        {
            return Task.CompletedTask;
        }

        /// <summary>
        /// 处理器方法执行前校验权限：不通过就短路（不调用 next），处理器不会执行
        /// </summary>
        public async Task OnPageHandlerExecutionAsync(PageHandlerExecutingContext context, PageHandlerExecutionDelegate next)
        {
            HttpContext httpContext = context.HttpContext;

            // 权限验证通过：照常执行页面处理器
            if (String.IsNullOrEmpty(Name) || PageBase.CheckPower(httpContext, Name))
            {
                await next.Invoke();
                return;
            }

            var method = httpContext.Request.Method;
            if (HttpMethods.IsGet(method))
            {
                context.Result = new LocalRedirectResult("~/AccessDenied");
            }
            else if (HttpMethods.IsPost(method) && UIHelper.IsFineUIAjaxPostBack())
            {
                // 页面打开后被撤权，回发在加载业务数据前就被拒绝。只提示权限变化，不再显示表单校验信息。
                PageContext.Execute(ClientCommand.Notify(PageBase.CHECK_POWER_FAIL_PAGE_MESSAGE, MessageBoxIcon.Warning));
                context.Result = UIHelper.Result(checkModelState: false);
            }
            else
            {
                // 普通表单提交等请求不会执行 FineUI 客户端命令。
                context.Result = new StatusCodeResult(StatusCodes.Status403Forbidden);
            }
        }
    }
}
