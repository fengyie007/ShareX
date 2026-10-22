# AGENTS.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## 仓库定位

ShareX 的个人 fork(origin: fengyie007/ShareX),历史从 21.0.0 开始。日常改动提交到 `me` 分支;`main` 保持干净,仅用于同步上游。提交信息沿用现有风格:简短英文祈使句(如 `add Brotli binary decode for qrcode`)。

## 构建与验证

- **不要自行构建来验证改动**——用户会在 Visual Studio 中自行构建运行。仅在被明确要求时才执行构建。
- 仓库没有测试项目,验证 = 编译通过 + 用户手动运行。
- 若被要求构建:需 Windows + .NET 9 SDK;平台只有 x64/ARM64(无 AnyCPU);配置为 Release/Debug/Steam/MicrosoftStore/MicrosoftStoreDebug(Steam 不支持 ARM64)。CI 使用的命令:

  ```
  dotnet restore --runtime win-x64 ShareX.sln
  dotnet build --no-restore --configuration Debug -p:Platform=x64 --self-contained true /m:1 ShareX.sln
  ```

- 发布构建命令(Release,依赖框架自包含关闭):

  ```
  dotnet publish -c Release -r win-x64 --self-contained false ShareX\ShareX.csproj
  ```

## 结构要点

- 版本号在 `Directory.build.props` 的 `<Version>`;NuGet 包版本集中在 `Directory.Packages.props`——csproj 里的 `PackageReference` 不写 `Version` 属性。
- 除 ShareX.ImageEditor / ShareX.ImageEditor.App(Avalonia)外,其余项目均为 WinForms。ImageEditor.App 是独立进程,输出到 `ShareX\bin`,主程序以 `ReferenceOutputAssembly=false` 引用它。
- `ShareX.UploadersLib/APIKeys/APIKeys.cs` 中密钥全为空串;真实密钥放同目录 `APIKeysLocal.cs`(partial class,已 gitignore)。不要把任何密钥写进被跟踪的文件。

## WinForms 窗体与本地化

- 窗体三件套 `.cs` / `.Designer.cs` / `.resx` 靠手工保持同步:控件字段与事件绑定在 Designer.cs,位置/大小/文本等布局属性大多在 .resx。改 UI 时三个文件都要检查并同步。
- 修改 UI 字符串时只更新基础 `.resx` 和 `.zh-CN.resx`;其余 20 多种语言的翻译文件不要动(上游经 Crowdin 维护)。
- 资源类由 ResXFileCodeGenerator 生成(`Properties/Resources.resx` → `Resources.Designer.cs`),不要手改 Designer 生成的资源类。

## 代码风格

- 每个 .cs 文件以 GPL v3 许可头开头(`#region License Information (GPL v3)`,copyright 2007-2026 ShareX Team);新建文件时照抄现有文件的头。
- CRLF 行尾;**文件末尾不加换行符**(`insert_final_newline = false`);C# 用 4 空格缩进,XML/.resx/.props/.csproj 用 2 空格。
- 仓库整体未启用 nullable(仅 ShareX.ImageEditor.App 启用);ShareX.HelpersLib 允许 unsafe 代码。

