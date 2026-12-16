using System;

namespace FineUI.Core.AppBox
{
    /// <summary>
    /// 页面和事件共用权限名称。页面访问由页面过滤器检查，具体操作由 FineUI 在调用事件前检查。
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public partial class CheckPowerAttribute
    {
        // 保留命名属性写法，例如 [CheckPower(Name = "CoreRoleView")]。
        public CheckPowerAttribute()
        {
        }

        public CheckPowerAttribute(string name)
        {
            Name = name;
        }

        /// <summary>权限表中的名称，来自构造参数或命名属性。默认未指定，回发事件必须填写。</summary>
        public string Name { get; set; }
    }
}
