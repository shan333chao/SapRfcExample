using System;
using System.ComponentModel;
using Spectre.Console;

namespace SapRfcExample.Models
{
    /// <summary>
    /// 供应商数据模型
    /// </summary>
    [Description("供应商数据")]
    public class SupplierData
    {
        /// <summary>
        /// 公司代码
        /// </summary>
        [Description("公司代码")]
        [TableColumn(Order = 3, Alignment = Justify.Center)]
        public string BUKRS { get; set; }

        /// <summary>
        /// 供应商账号
        /// </summary>
        [Description("供应商账号")]
        [TableColumn(Order = 1, Alignment = Justify.Center)]
        public string LIFNR { get; set; }

        /// <summary>
        /// 供应商名称
        /// </summary>
        [Description("供应商名称")]
        [TableColumn(Order = 2, Alignment = Justify.Left)]
        public string NAME1 { get; set; }

        /// <summary>
        /// 采购组织
        /// </summary>
        [Description("采购组织")]
        [TableColumn(Order = 4, Alignment = Justify.Center)]
        public string EKORG { get; set; }

        /// <summary>
        /// 行业代码
        /// </summary>
        [Description("行业代码")]
        public string BRSCH { get; set; }

        /// <summary>
        /// 删除标志
        /// </summary>
        [Description("删除标志")]
        [TableColumn(Order = 5, Alignment = Justify.Center)]
        public string LOEVM { get; set; }

        /// <summary>
        /// 记账冻结
        /// </summary>
        [Description("记账冻结")]
        [TableColumn(Order = 6, Alignment = Justify.Center)]
        public string SPERR { get; set; }

        /// <summary>
        /// 采购冻结
        /// </summary>
        [Description("采购冻结")]
        [TableColumn(Order = 7, Alignment = Justify.Center)]
        public string SPERM { get; set; }

        /// <summary>
        /// 冻结功能
        /// </summary>
        [Description("冻结功能")]
        public string SPERQ { get; set; }

        /// <summary>
        /// 付款冻结
        /// </summary>
        [Description("付款冻结")]
        public string ZAHLS { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        [Description("修改时间")]
        public string UDATE { get; set; }

        /// <summary>
        /// 币种
        /// </summary>
        [Description("币种")]
        public string WAERS { get; set; }
    }
}
