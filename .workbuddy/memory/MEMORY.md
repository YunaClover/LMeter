# LMeterCN 项目长期约定

## 仓库关系
- 上游：`lichie567/LMeter`（本仓库已加 `upstream` remote）。
- 本项目：`YunaClover/LMeterCN`，是 LMeter 的汉化分支。
- 拉取上游需绕过失效代理（见每日日志 2026-10-15 的环境提示）。

## 代码约定：与上游保持一致
- **所有源码以 `upstream/main` 为基线**，不要引入上游没有的重命名/重构（例：私有字段用上游的 `m_` 前缀，不要改成 `_`）。
- 上游更新后可直接合并，尽量减少冲突面。

## 汉化约定：单一文件
- 唯一汉化文件：`LMeter/Localization/zh-CN.json`（英文原文 → 中文，内嵌资源）。
- 取值：`LMeter/Localization/Loc.cs` 的 `Tr()`；文件顶部需 `using static LMeter.Localization.Loc;`。
  - 无参：`Tr("Lock")`
  - 含占位符：`Tr("Edit Condition {0}", index + 1)`
- **源码里保留英文原文**，中文只放 JSON。
- key 规则：默认用英文原文；同一英文多译时才用「区块.原文」形式的作用域 key
  （已有：`General.Size`/`Fonts.Size`，`General.Background Color`/`Bars.Background Color`/`BarText.Background Color`，`Bars.Text Color`/`BarText.Text Color`）。
- 未命中词典时返回英文原文（漏翻显示英文，不报错）。

## 本项目保留的独有改动
- 功能：「纷争前线」区域筛选（`Enums.cs` 的 `ZoneType.FrontLine`、`CharacterState.cs` 的 `m_frontlineIds`、`VisibilityConfig.cs` 的单选按钮）。
- 功能：自定义默认 DPS 面板模板（`Helpers/DefaultProfiles.cs` 的 `DEFAULT_DPS_METER`）。
- 元数据：版本号 0.4.4.5、自定义图标、`repo.json`/`LMeter.json`/`README.md` 指向 YunaClover/LMeter。

## 构建
- `dotnet build LMeter/LMeter.csproj -c Debug`（Dalamud.NET.Sdk/15.0.0，本机可编译通过）。
