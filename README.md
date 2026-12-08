# 更大的储水罐（100 L）

《深空当铺：可能是偷的》原生 Mod，适配游戏 0.46D（Steam 构建 26525552）。新罐从 20 L 起步，可用废金属或金属锭扩容到 100 L。

[Steam 创意工坊](https://steamcommunity.com/sharedfiles/filedetails/?id=3852907128)

## 使用与验证

订阅工坊条目后，启动游戏，在主菜单的「模组」里启用本 Mod，随后重启。也可以将构建生成的 `bigger_water_tank_100l` 文件夹复制到游戏的 `Mods` 目录后启用。

在独立测试存档中，对一只 50 L 的自有储水罐使用一份废金属，确认容量涨到 52 L。再用废金属或金属锭升级至 100 L，确认两种材料都无法继续扩容。实际注水超过 50 L，再加满到 100 L。保存并重进，确认容量和水量可读回。

禁用并重启后，之后的升级恢复原版 50 L 上限。已扩容并保存的罐子会保留其容量和水量。要回到扩容前的物品状态，请打开启用前保留的测试存档。

## 构建

需要 Windows 上的 PowerShell、本机 .NET SDK 和该版本的游戏。脚本引用本地游戏程序集。

```powershell
.\build.ps1 -GameDir 'C:\path\to\Probably Stolen'
```

安装文件生成在 `build\bigger_water_tank_100l`。Mod 使用官方 `IMod` 启停入口和游戏自带的 Harmony，修改储水罐升级资格判断及容量封顶两处逻辑。

[官方 Mod 制作指南](https://github.com/dragonpan2/probably-stolen-modding/blob/main/ModdingGuide.zh-CN.md)
