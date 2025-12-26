using System.ComponentModel;
using Spectre.Console;

namespace SapRfcExample.Models
{
    /// <summary>
    /// SAP物料数据模型
    /// </summary>
    [Description("物料数据")]
    public class MaterialData
    {
        /// <summary>
        /// 物料号
        /// </summary>
        [Description("物料号")]
        [TableColumn(Order = 1, Alignment = Justify.Center)]
        public string MATNR { get; set; } = string.Empty;

        /// <summary>
        /// 物料描述
        /// </summary>
        [Description("物料描述")]
        [TableColumn(Order = 2, Alignment = Justify.Left)]
        public string MAKTX { get; set; } = string.Empty;

        /// <summary>
        /// 基本计量单位
        /// </summary>
        [Description("计量单位")]
        [TableColumn(Order = 5, Alignment = Justify.Center)]
        public string MEINS { get; set; } = string.Empty;

        /// <summary>
        /// 工厂
        /// </summary>
        [Description("工厂")]
        [TableColumn(Order = 3, Alignment = Justify.Center)]
        public string WERKS { get; set; } = string.Empty;

        /// <summary>
        /// 启用状态（删除标识符）
        /// </summary>
        [Description("启用状态")]
        public string LVORM { get; set; } = string.Empty;

        /// <summary>
        /// 标识符:固体/液体
        /// </summary>
        [Description("固体/液体")]
        public string ILOOS { get; set; } = string.Empty;

        /// <summary>
        /// 最后修改时间
        /// </summary>
        [Description("最后修改时间")]
        public string LAEDA { get; set; } = string.Empty;

        /// <summary>
        /// 物料组
        /// </summary>
        [Description("物料组")]
        public string MATKL { get; set; } = string.Empty;

        /// <summary>
        /// 物料类型
        /// </summary>
        [Description("物料类型")]
        [TableColumn(Order = 4, Alignment = Justify.Center)]
        public string MTART { get; set; } = string.Empty;

        /// <summary>
        /// 有效保质期
        /// </summary>
        [Description("有效保质期")]
        public string MAXLZ { get; set; } = string.Empty;

        /// <summary>
        /// 有效保质期单位
        /// </summary>
        [Description("保质期单位")]
        public string LZEIH { get; set; } = string.Empty;

        /// <summary>
        /// 毛重
        /// </summary>
        [Description("毛重")]
        [TableColumn(Order = 6, Alignment = Justify.Right)]
        public string BRGEW { get; set; } = string.Empty;

        /// <summary>
        /// 净重
        /// </summary>
        [Description("净重")]
        [TableColumn(Order = 7, Alignment = Justify.Right)]
        public string NTGEW { get; set; } = string.Empty;

        /// <summary>
        /// MRP控制者
        /// </summary>
        [Description("MRP控制者")]
        public string DISPO { get; set; } = string.Empty;

        public override string ToString()
        {
            return $"物料号: {MATNR}, 物料描述: {MAKTX}, 工厂: {WERKS}, 物料类型: {MTART}";
        }
    }
}
