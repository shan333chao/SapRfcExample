using System;
using System.Collections.Generic;
using System.ComponentModel;
using Spectre.Console;

namespace SapRfcExample.Models
{
    /// <summary>
    /// 采购订单主表数据
    /// </summary>
    [Description("采购订单")]
    public class PurchaseOrderData
    {
        /// <summary>
        /// 采购类型
        /// </summary>
        public string BSART { get; set; }

        /// <summary>
        /// 采购凭证号
        /// </summary>
        public string EBELN { get; set; }

        /// <summary>
        /// 供应商编号
        /// </summary>
        public string LIFNR { get; set; }

        /// <summary>
        /// 采购订单日期
        /// </summary>
        public string BEDAT { get; set; }

        /// <summary>
        /// 采购组织（收货单位）
        /// </summary>
        public string EKORG { get; set; }

        /// <summary>
        /// 采购组（负责人）
        /// </summary>
        public string EKGRP { get; set; }

        /// <summary>
        /// 公司代码
        /// </summary>
        public string BUKRS { get; set; }

        /// <summary>
        /// 采购合同号（只针对大豆）
        /// </summary>
        public string ZHTH { get; set; }

        /// <summary>
        /// 货主编码（只针对大豆）
        /// </summary>
        public string ZHUOZ { get; set; }

        /// <summary>
        /// 货主名称（只针对大豆）
        /// </summary>
        public string ZHUOZ1 { get; set; }

        /// <summary>
        /// 大豆类型（只针对大豆）
        /// </summary>
        public string ZDDLX { get; set; }

        /// <summary>
        /// 大豆类型描述（只针对大豆）
        /// </summary>
        public string ZDDLX1 { get; set; }

        /// <summary>
        /// 标准号（只针对大豆）
        /// </summary>
        public string ZBZNO { get; set; }

        /// <summary>
        /// 标准描述（只针对大豆）
        /// </summary>
        public string ZBZTX { get; set; }

        /// <summary>
        /// 明细行列表
        /// </summary>
        public List<PurchaseOrderItemData> Items { get; set; }
    }

    /// <summary>
    /// 采购订单明细数据
    /// </summary>
    [Description("订单明细")]
    public class PurchaseOrderItemData
    {
        /// <summary>
        /// 采购凭证号
        /// </summary>
        public string EBELN { get; set; }

        /// <summary>
        /// 行号（项目）
        /// </summary>
        [Description("行号")]
        [TableColumn(Order = 1, Alignment = Justify.Center)]
        public string EBELP { get; set; }

        /// <summary>
        /// 项目类别（区分外协）
        /// </summary>
        [Description("项目类别")]
        public string PSTYP { get; set; }

        /// <summary>
        /// 物料编号
        /// </summary>
        [Description("物料编号")]
        [TableColumn(Order = 2, Alignment = Justify.Center)]
        public string MATNR { get; set; }

        /// <summary>
        /// 物料描述（短文本）
        /// </summary>
        [Description("物料描述")]
        [TableColumn(Order = 3, Alignment = Justify.Left, MaxWidth = 35)]
        public string TXZ01 { get; set; }

        /// <summary>
        /// 采购订单数量
        /// </summary>
        [Description("数量")]
        [TableColumn(Order = 4, Alignment = Justify.Right)]
        public string MENGE { get; set; }

        /// <summary>
        /// 物料凭证
        /// </summary>
        public string MBLNR { get; set; }

        /// <summary>
        /// 物料凭证项目号
        /// </summary>
        public string ZEILE { get; set; }

        /// <summary>
        /// 订单单位
        /// </summary>
        [Description("单位")]
        [TableColumn(Order = 5, Alignment = Justify.Center)]
        public string MEINS { get; set; }

        /// <summary>
        /// 交货时间
        /// </summary>
        [Description("交货时间")]
        public string EINDT { get; set; }

        /// <summary>
        /// 净价
        /// </summary>
        [Description("净价")]
        [TableColumn(Order = 6, Alignment = Justify.Right)]
        public string NETPR { get; set; }

        /// <summary>
        /// 价格单位
        /// </summary>
        public string PEINH { get; set; }

        /// <summary>
        /// 物料组
        /// </summary>
        public string MATKL { get; set; }

        /// <summary>
        /// 工厂
        /// </summary>
        [Description("工厂")]
        [TableColumn(Order = 7, Alignment = Justify.Center)]
        public string WERKS { get; set; }

        /// <summary>
        /// 库存地点
        /// </summary>
        public string LGORT { get; set; }

        /// <summary>
        /// 批次
        /// </summary>
        public string CHARG { get; set; }

        /// <summary>
        /// 申请者
        /// </summary>
        public string AFNAM { get; set; }

        /// <summary>
        /// 信息记录
        /// </summary>
        public string INFNR { get; set; }

        /// <summary>
        /// 退货项目（X为是，空为不退货）
        /// </summary>
        public string RETPO { get; set; }

        /// <summary>
        /// 免费项目（X为免费，空为不免费）
        /// </summary>
        public string UMSON { get; set; }

        /// <summary>
        /// 过量交货限度
        /// </summary>
        public string UEBTO { get; set; }

        /// <summary>
        /// 交货不足限度
        /// </summary>
        public string UNTTO { get; set; }

        /// <summary>
        /// 收货
        /// </summary>
        public string WEPOS { get; set; }

        /// <summary>
        /// 交货已完成
        /// </summary>
        public string ELIKZ { get; set; }

        /// <summary>
        /// 发票收据
        /// </summary>
        public string REPOS { get; set; }

        /// <summary>
        /// 基于收货的发票校验
        /// </summary>
        public string WEBRE { get; set; }

        /// <summary>
        /// 税码
        /// </summary>
        public string MWSKZ { get; set; }

        /// <summary>
        /// 采购计划
        /// </summary>
        public string ZDCCGJHH { get; set; }

        /// <summary>
        /// 采购计划行
        /// </summary>
        public string ZDCCGJHHH { get; set; }
    }
}
