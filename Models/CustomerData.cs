using System;
using System.ComponentModel;
using Spectre.Console;

namespace SapRfcExample.Models
{
    /// <summary>
    /// 客户数据模型
    /// </summary>
    [Description("客户信息")]
    public class CustomerData
    {
        /// <summary>
        /// 客户编号
        /// </summary>
        [Description("客户编号")]
        [TableColumn(Order = 1, Alignment = Justify.Center)]
        public string KUNNR { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        [Description("客户名称")]
        [TableColumn(Order = 2, Alignment = Justify.Left)]
        public string NAME1 { get; set; }

        /// <summary>
        /// 业务员编码
        /// </summary>
        [Description("业务员编码")]
        [TableColumn(Order = 3, Alignment = Justify.Center)]
        public string KUNN2 { get; set; }

        /// <summary>
        /// 业务员名称
        /// </summary>
        [Description("业务员名称")]
        [TableColumn(Order = 4, Alignment = Justify.Left, MaxWidth = 25)]
        public string NAME2 { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        [Description("修改时间")]
        [TableColumn(Order = 5, Alignment = Justify.Center)]
        public string UDATE { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>
        [Description("删除标志")]
        [TableColumn(Order = 6, Alignment = Justify.Center)]
        public string LOEVM { get; set; }
    }
}
