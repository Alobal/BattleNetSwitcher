# 战网账号切换器

Windows 桌面工具，基于 [DefeatMan/BattleNetSwitcher](https://github.com/DefeatMan/BattleNetSwitcher) 精简。保留原版账号界面、区服管理和本地快照，沿用已有账号本、配置和快照目录。

## 使用

1. 在战网客户端登录账号并勾选“记住密码”。
2. 打开切换器，选择区服。若列表中缺少账号，点“添加账号”填写邮箱，也可以从对话框启动战网并等待登录。
3. 双击账号或点击“切换”。工具关闭战网，按设置更新源账号快照、恢复目标快照，备份并修改战网配置，再按目标区服启动客户端。

同一邮箱在不同区服有独立快照。完成登录验证后，可以点“更新当前快照”。会话过期时仍需在客户端完成登录。设置页可以调整快照选项，也可以指定便携版战网程序和配置文件的路径。

## 构建

在装有 .NET 8 SDK 或更高版本的 Windows 上运行：

~~~powershell
dotnet build BattleNetSwitcher/BattleNetSwitcher.csproj -c Release
~~~

启动生成的 BattleNetSwitcher/bin/Release/net8.0-windows/BattleNetSwitcher.exe。此构建使用 .NET 8 Desktop Runtime。
