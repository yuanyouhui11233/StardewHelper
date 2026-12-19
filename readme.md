# StardewHelper · 星露谷养老助手

给 macOS Steam 版《星露谷物语》单人玩家的 C# Mod。可以在农场边走边收菜、抚摸动物、收取加工品，也可以辅助钓鱼、整理背包和放慢游戏时钟。

**快捷入口**　单人存档中，等角色可自由行动时按 **K** 打开中文控制面板，**V** 打开全局仓库，**J** 向附近箱子归仓，**P** 暂停或恢复。按 Esc 退出输入状态或关闭面板。自动出货默认关闭。

**验证范围**　0.2.0 针对 Stardew Valley 1.6.15、SMAPI 4.5.2 构建。54 项独立规则检查通过。以临时测试 Mod 在标题界面构造箱子和物品，完成 18 项游戏环境断言并检查中文界面渲染。实际存档的跨日保存、定时出货和其他 Mod 兼容性仍需实测。

## 中文控制面板（K）

左侧按农场、钓鱼、仓储、时间和快捷键分类。搜索会跨分类匹配名称、说明和关键词，如“归仓”、`fish`、`shouhuo`。点击清空回到分类列表，滚轮或底部按钮翻页。

- **农场**　收获、抚摸、加工可分别开关并调节半径。关闭“加工时自动投料”可只收成品。
- **钓鱼**　总开关下独立控制提竿和绿条跟随。关闭总开关后两项都停止，子选项保留。
- **仓储与时间**　调整附近归仓范围，打开全局仓库，或在时间分类切换时钟流速。
- **快捷键**　点击功能右侧的按键，按 A 至 Z 或 F1 至 F12，Esc 取消。面板检查助手内部重键，不检测原版或其他 Mod 的绑定。重置仅恢复四个默认快捷键。

## 全局仓库（V）

按需扫描常驻地图和建筑室内的玩家普通箱与大箱。排除随机生成的临时场景、冰箱、特殊箱和被占用的箱子。列表按堆显示，括号内是箱子坐标，建筑内另有方括号表示建筑在外部的位置。

| 功能 | 用法与边界 |
| --- | --- |
| 库存与取出 | 每行可取 1、10 或整堆。背包只能容纳一部分时，余量留在原箱。 |
| 搜索 | 输入物品名、类别、地点或物品编号。底部显示筛选后的总堆数和总件数。输入法不便时可输入编号，如木材 388。 |
| 全局智能归仓 | 依次寻找可堆叠、同物品编号、仅装同一类别的箱子。空箱先放样品，混装箱不参与类别推断。搜索词只过滤显示，归仓处理整个背包的可移动格。 |
| 跨箱制作 | 点击右上角进入原版制作页，材料来自背包和可用箱子。普通制作页和烹饪页不受影响。锁格和出货保留量不限制配方扣料。 |
| 背包锁定 | 点击切换。首行默认锁定，手动解锁后仅参与全局归仓。J 始终保护首行。当前选中格、任务物品和不可堆叠物品不参与归仓。锁定按位置生效。 |
| 自动出货 | 在库存行点击“留存”，按物品编号与品质设置全仓合计最低数量，再到“出货规则”页预览并确认开启。支持修改、删除和关闭。 |

**出货示例**　两个箱子分别有 40 和 75 个普通木材，保留量设为 100，出货时合计 115 件，移动 15 件到农场出货箱，夜间由游戏结算。背包和未设置规则的物品不参与。保留量设为 0 会出货所有匹配库存。

- 仅在单人游戏的时钟跨过 18:00 时检查一次。提前睡觉、助手暂停、剧情、切换场景或失焦等导致错过时不补发。关闭规则不会撤回已出货的物品。
- 仅开放可出售、可堆叠、有正售价的普通数字编号物品。排除任务物品、配方、特殊物品、带自定义数据或加工原料标记的物品。没有“留存”按钮的物品不参与。
- 锁格和出货规则通过 SMAPI 的 `storage-v1` 数据随当前存档保存，未保存当天进度就退出会丢失本次调整。其他设置写入全局配置。

## 功能与操作边界

| 功能 | 怎么用 | 哪些情况会跳过 |
| --- | --- | --- |
| 钓鱼辅助 | 手动抛竿，咬钩后自动提竿，小游戏中让绿条跟随鱼 | 需要自己确认渔获和再次抛竿。不会主动追宝箱，也不直接判定成功 |
| 一键归仓 | 站在箱子旁按 J。只有箱内已有可堆叠的同类物品才会存入 | 保留背包前 12 格、选中格、任务物品和不可堆叠物品。跳过冰箱、占用中和特殊功能箱子 |
| 自动加工 | 靠近酒桶或罐头瓶时收成品。手持普通品质果蔬时，尝试给空机器投料 | 不取箱中原料，不投星级或任务物品。背包放不下成品时不收取 |
| 自动收获 | 在农场或温室靠近成熟的手摘作物 | 跳过镰刀作物、枯萎作物、盆栽和背包无空格的情况 |
| 自动抚摸 | 19:00 前靠近同一地点内、默认距离不超过 2 格的牲畜 | 跳过当天已摸过的动物。猫狗不在范围内 |
| 时间流速 | 点击菜单的时间行，依次切换 100%、75%、50% | 只调整游戏时钟的累计速度，角色移动和动画速度保持原样 |

附近归仓、加工和收获默认检查以角色所在格为中心的 **3×3** 区域，包含对角格，可在面板调整范围。附近归仓可处理多个普通箱和大箱，按从上到下、从左到右的顺序尝试。只有一排背包时，J 不会移动任何物品。

> **投料会消耗物品。** 开启加工后，站在一排空酒桶旁可能连续投入多份手持果蔬。如果只想收成品，关闭自动投料或切换到工具。P 只暂停助手，不会撤销已发生的操作或暂停游戏。

## 双击启动与重新构建（macOS）

游戏功能由 SMAPI 加载 C# 类库。附带的 Swift 启动器负责安装助手和打开 Steam，本身不运行游戏逻辑。

1. 打开 `dist/星露谷养老助手.app`。若缺少 SMAPI，按提示前往官网下载，安装完成后重新打开启动器。
2. 首次安装或更换版本时，先退出游戏再选“安装并启动”。启动器仅写入助手的 DLL 和清单，保留配置。已安装相同版本且文件一致时，直接通过 Steam 启动游戏。
3. 进入单人存档，等角色能自由移动后按 **K**。以后也可以从 Steam 直接启动。

启动器按 Mac 默认 Steam 库定位游戏。自定义游戏库请按下文手动安装。使用编译好的应用无需 .NET SDK。

**从源码重新打包**　需要 Xcode Command Line Tools、可构建 net6.0 的 .NET SDK 和 SMAPI 程序集。在项目根目录运行以下命令，也可以在 Finder 双击 `macOS/build.command`。

```bash
./macOS/build.command
open "dist/星露谷养老助手.app"
```

脚本会编译 C# 和 Swift，将 Mod 放进应用资源目录并做本机临时签名。它只检查安装状态，不启动游戏。可用 `GAME_PATH` 和 `SMAPI_PATH` 指定编译依赖位置。没有全局 SDK 或游戏目录内的 SMAPI 时，脚本也会查找本地的 `artifacts/sdk/dotnet` 和 `artifacts/api/StardewModdingAPI.dll`。这些本地依赖及 `dist/` 不随 Git 提交。

## 安装与更新

1. 退出游戏。从 [SMAPI 官网](https://smapi.io/) 获取安装包，按 [macOS 安装指南](https://stardewvalleywiki.com/Modding:Installing_SMAPI_on_Mac) 安装。建议先启动一次，确认 SMAPI 能运行，再退出游戏。
2. 解压发布包，将包含 `manifest.json` 和 `StardewHelper.dll` 的 `StardewHelper` 文件夹放入游戏的 `Mods` 目录。如果手里是源码，先按下文编译。
3. 从 Steam 启动游戏，检查 SMAPI 加载列表中是否有“星露谷养老助手”。进入单人存档按 K。

默认安装位置如下。使用自定义 Steam 库时，通过 Steam 的“浏览本地文件”找到实际目录。

```text
~/Library/Application Support/Steam/steamapps/common/Stardew Valley/Contents/MacOS/
└── Mods/
    └── StardewHelper/
        ├── manifest.json
        ├── StardewHelper.dll
        └── config.json          首次读取配置时由 SMAPI 生成
```

更新时退出游戏，只替换 DLL 和清单，保留配置。卸载时将整个 `StardewHelper` 文件夹移出 `Mods`。卸载后不再执行仓储规则，已保存的收获、投料和物品移动会保留。

## 配置与快捷键

K 面板点击后立即保存，设置由同一安装目录下的存档共享。退出游戏后可编辑 `Mods/StardewHelper/config.json` 改键，四个按键请设为不同的 [SMAPI 按键名](https://stardewvalleywiki.com/Modding:Player_Guide/Key_Bindings)。按 P 的暂停状态只持续到返回标题界面。

```json
{
  "MenuKey": "K",
  "StorageKey": "V",
  "StashKey": "J",
  "PauseKey": "P",
  "Fishing": false,
  "Harvest": false,
  "PetAnimals": false,
  "Machines": false,
  "AutoLoad": true,
  "AutoHook": true,
  "FollowFish": true,
  "HarvestRadius": 1,
  "PetRadius": 2,
  "MachineRadius": 1,
  "StashRadius": 1,
  "ClockPercent": 100
}
```

`ClockPercent` 只接受 50、75、100，其他整数按 100 处理。若要恢复初始值，退出游戏后把 `config.json` 改名为 `config.json.bak`，重新启动。

## 技术与实现

使用 C# 10 和 .NET 6。SMAPI 加载程序集并调用 `ModEntry.Entry`，通过事件驱动各功能。中文菜单继承游戏的 `IClickableMenu`，用 MonoGame 的 `SpriteBatch` 绘制。项目直接引用本机游戏程序集，无需截屏、模拟键鼠或修改游戏文件。

### 目录与职责

```text
StardewHelper/
├── readme.md
├── manifest.json                 SMAPI 标识、版本、入口 DLL 和最低 API 版本
├── StardewHelper.csproj          编译目标、本地依赖路径和输出规则
├── macOS/
│   ├── build.command             构建本机启动器并打包 Mod
│   ├── main.swift                检查环境、确认安装、调用 Steam
│   └── Info.plist                应用名称和入口
├── src/
│   ├── ModEntry.cs               注册事件、检查游戏状态、调度功能、异常暂停
│   ├── ModConfig.cs              配置字段和默认按键
│   ├── Core/                     与游戏运行环境无关的逻辑
│   │   ├── GameClock.cs          流速档位、毫秒增量和余数
│   │   ├── InventoryRules.cs     归仓保护、机器白名单、投料条件
│   │   ├── PanelRules.cs         按键冲突、参数范围、搜索
│   │   └── StorageRules.cs       存档设置、归仓优先级、出货条件
│   ├── Storage/
│   │   ├── Depot.cs              扫描、筛选、物品转移
│   │   └── Shipping.cs           重新统计余量、放入出货箱
│   ├── Features/                 与游戏对象交互的代码
│   │   ├── Nearby.cs             共享的 3×3 格子遍历顺序
│   │   ├── FishingAssist.cs      咬钩判断、提竿、绿条位置
│   │   ├── Stash.cs              选择附近箱子并调用 Depot
│   │   ├── MachineAssist.cs      成品收取和原料投入
│   │   ├── HarvestAssist.cs      检查耕地并触发手摘
│   │   └── PetAssist.cs          检查距离和当天抚摸状态
│   └── UI/
│       ├── PanelMenu.cs          公用布局、点击与输入
│       ├── SettingsMenu.cs       功能分类、关键词、录入按键
│       ├── StorageMenu.cs        列表、筛选、制作和导航
│       ├── StorageMenu.Draw.cs   库存与锁格界面
│       └── StorageMenu.Shipping.cs  保留量编辑与出货确认
└── tests/
    ├── Checks.csproj             仅编译 Core 和检查程序
    └── Program.cs                无需启动游戏的回归检查
```

### 从事件到游戏操作

- **按键**　`ButtonPressed` 处理菜单、暂停和归仓。归仓先用 `canStackWith` 判断已有物品，再把 `Chest.addItem` 的返回余量放回原格，避免箱子装不下时清空背包格。
- **每次更新**　`UpdateTicked` 中，钓鱼模块根据 `FishingRod` 的咬钩状态调用 `DoFunction`。进入 `BobberBar` 后调整绿条位置和速度，渔获进度仍由游戏计算。
- **每 15 次更新**　角色可自由行动时，依次尝试抚摸、加工、收获。每个模块每轮最多处理一个目标。使用 `FarmAnimal.pet`、机器的 `checkForAction` / `PlaceInMachine` 和 `HoeDirt.performUseAction`。投料由游戏扣除原料，调用方不能再扣一次。
- **时间**　`GameClock.Scale` 只缩放 `Game1.gameTimeInterval` 相对于上次写回值的增量，保留不足 1 毫秒的余数。发现计时回绕时重新取基准，因此实际倍率是近似值。切换档位、暂停、换日和返回标题时重置计时状态。

联机、分屏、剧情、节庆事件、淡入淡出以及窗口失焦时跳过操作。自动更新或归仓抛出异常时，助手暂停并将堆栈写入 SMAPI 日志。其他修改时钟、钓鱼条或机器交互的 Mod 可能产生冲突，排查时先关闭重叠功能。

## 本地开发

构建基线是 .NET SDK 6.0.428，目标为 `net6.0`。本机 Steam 游戏与 SMAPI 的程序集为 x64，项目使用相同的目标架构。只运行规则检查时无需安装游戏或 SMAPI。

```bash
cd ~/code/StardewHelper
dotnet --list-sdks
dotnet run --project tests/Checks.csproj
dotnet build StardewHelper.csproj -c Release
```

项目默认从上面的 Steam 目录读取游戏和 SMAPI 的 DLL。自定义路径时，把下方变量改为实际包含相应 DLL 的目录。

```bash
GAME="$HOME/Library/Application Support/Steam/steamapps/common/Stardew Valley/Contents/MacOS"
dotnet build -c Release -p:GamePath="$GAME" -p:SmapiPath="$GAME"
```

单独执行 dotnet build 只写入项目的 `bin` 和 `obj` 目录。确认游戏已退出、上面的 `GAME` 已设置且 SMAPI 已安装后，可执行以下命令部署。只复制两个发布文件，保留现有配置。

```bash
if [ -f "$GAME/StardewModdingAPI.dll" ] && [ -d "$GAME/Mods" ]; then
  mkdir -p "$GAME/Mods/StardewHelper"
  cp bin/Release/net6.0/{manifest.json,StardewHelper.dll} "$GAME/Mods/StardewHelper/"
fi
```

## 维护与回归

| 想改什么 | 从哪里开始 | 改完检查什么 |
| --- | --- | --- |
| 新增可开关功能 | 在 `ModConfig` 加默认关闭的字段，在 `Features` 实现操作，在 `ModEntry` 选择触发事件，最后在 `SettingsMenu` 加一行 | 关闭时无副作用，P 能暂停，重启后配置保留 |
| 修改归仓或加工规则 | 在 `InventoryRules` 或 `StorageRules` 写条件，在 `tests/Program.cs` 增加正反例。交互仍留在对应功能文件 | 满箱、部分堆叠、任务物品和手持物品的数量变化 |
| 修改作用范围 | `Nearby.Tiles` 同时影响附近归仓、加工和收获。抚摸半径在 `PetAssist` 中单独计算 | 角色脚下、对角格和范围外一格 |
| 升级游戏或 SMAPI | 重新编译，核对 `BobberBar` 字段、机器 ID、扣料行为和时钟回绕 | 跑规则检查和下方实测，确认后更新清单版本和本文验证范围 |

发布时保留 `UniqueID`，同步更新 `manifest.json` 的 `Version` 和发布包名。改配置键名时需要迁移旧值。发布包只放本项目的 DLL 和清单，不打包游戏文件、SMAPI 或个人配置。

### 游戏内验收清单

- [ ] V 搜索木材，核对地点和总数。尝试满背包取出和只剩一个堆叠位置时取 10。
- [ ] 验证锁格与留存规则跨日保留、切换存档隔离。分别测试关闭出货、暂停和开启后经过 18:00 的结果。
- [ ] 放入两箱共 50 个木材，从 V 的跨箱制作页制作木箱，检查消耗与产物。
- [ ] K 搜索、切换分类、调整半径、重绑和恢复快捷键，重启检查设置。

- [ ] 用中文界面打开 K 菜单，逐项切换并重启。检查 P 暂停时 J 和自动操作都不生效。
- [ ] 背包第二行放 10 个木材，普通箱只留一个已有 998 个木材的格子，其余格填满。按 J 后箱内应为 999，背包剩 9，首行不变。
- [ ] 用一台空酒桶和两份普通果蔬检查只扣一份。换成银星果蔬确认不投料，再检查背包满时成品仍在机器中。
- [ ] 对比手摘作物与镰刀作物，检查可重复收获作物是否保留。靠近同一只牲畜两次，确认当天只抚摸一次。
- [ ] 手动抛竿，确认咬钩提竿、跟条、结算和下一次手动抛竿。钓鱼时按 P 应能接回控制。
- [ ] 在同一地点比较三个档位走过 30 个游戏分钟的用时，检查打开菜单、跨日、切回标题后是否正常。

### 常见问题

- **按 K 没反应**　检查 SMAPI 是否加载了 Mod、是否进入单人存档、是否正在使用工具。若按键冲突，退出游戏后编辑配置。
- **归仓显示 0 件**　检查背包是否已扩容、目标物品是否位于第二行以后、附近箱内是否已有可堆叠的同类物品。
- **助手因异常暂停**　先保留 `~/.config/StardewValley/ErrorLogs/SMAPI-latest.txt`，记录游戏、SMAPI 和 Mod 版本，以及触发前的操作。关闭相应功能后再按 P 恢复。
