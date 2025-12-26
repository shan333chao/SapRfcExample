using Spectre.Console;
using System;

namespace SapRfcExample.Models
{
    /// <summary>
    /// 表格列配置特性
    /// </summary>
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class TableColumnAttribute : Attribute
    {
        /// <summary>
        /// 显示顺序
        /// </summary>
        public int Order { get; set; }

        /// <summary>
        /// 对齐方式
        /// </summary>
        public Justify Alignment { get; set; } = Justify.Left;

        /// <summary>
        /// 最大宽度（用于截断长文本）
        /// </summary>
        public int MaxWidth { get; set; } = 35;
    }
}
