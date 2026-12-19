import AppKit

let fm = FileManager.default
let game = fm.homeDirectoryForCurrentUser.appendingPathComponent(
    "Library/Application Support/Steam/steamapps/common/Stardew Valley/Contents/MacOS")
let payload = Bundle.main.resourceURL!.appendingPathComponent("StardewHelper")
let steamURL = URL(string: "steam://rungameid/413150")!
let files = ["manifest.json", "StardewHelper.dll"]

struct Installation {
    let root: URL
    var target: URL { root.appendingPathComponent("Mods/StardewHelper") }
    var gamePresent: Bool { fm.fileExists(atPath: root.appendingPathComponent("Stardew Valley.dll").path) }
    var smapiPresent: Bool {
        fm.fileExists(atPath: root.appendingPathComponent("StardewModdingAPI.dll").path)
        && fm.isExecutableFile(atPath: root.appendingPathComponent("StardewModdingAPI").path)
    }
    var matches: Bool {
        files.allSatisfy {
            fm.contentsEqual(atPath: payload.appendingPathComponent($0).path,
                             andPath: target.appendingPathComponent($0).path)
        }
    }

    func install() throws {
        let parent = target.deletingLastPathComponent()
        for dir in [parent, target] where (try? fm.destinationOfSymbolicLink(atPath: dir.path)) != nil {
            throw failure("目录是符号链接，请手动安装以确认目标位置。")
        }
        let existing = target.appendingPathComponent("manifest.json")
        if fm.fileExists(atPath: target.path), !(try fm.contentsOfDirectory(atPath: target.path)).isEmpty {
            let old = try JSONDecoder().decode(Manifest.self, from: Data(contentsOf: existing))
            let new = try JSONDecoder().decode(Manifest.self, from: Data(contentsOf: payload.appendingPathComponent("manifest.json")))
            guard old.UniqueID == new.UniqueID,
                  old.Version.compare(new.Version, options: .numeric) != .orderedDescending else {
                throw failure("目标目录中已有其他 Mod 或更新版本，未覆盖。")
            }
        }
        try fm.createDirectory(at: target, withIntermediateDirectories: true)
        for name in files {
            let data = try Data(contentsOf: payload.appendingPathComponent(name))
            try data.write(to: target.appendingPathComponent(name), options: .atomic)
        }
    }
}

struct Manifest: Decodable { let UniqueID: String; let Version: String }
func failure(_ text: String) -> NSError {
    NSError(domain: "StardewHelper", code: 1, userInfo: [NSLocalizedDescriptionKey: text])
}

@discardableResult
func ask(_ title: String, _ detail: String, _ buttons: [String] = ["好"]) -> Int {
    let alert = NSAlert()
    alert.messageText = title
    alert.informativeText = detail
    for label in buttons { alert.addButton(withTitle: label) }
    return alert.runModal().rawValue - NSApplication.ModalResponse.alertFirstButtonReturn.rawValue
}

func run(_ mod: Installation) throws {
    guard mod.gamePresent else {
        ask("未找到星露谷", "请检查 Steam 游戏目录。\n" + game.path)
        return
    }
    guard mod.smapiPresent else {
        let choice = ask("请先安装 SMAPI 4.5.2 或更高版本",
            "退出游戏，下载并解压官方安装包，打开 install on macOS.command，按提示安装。完成后重新打开本应用。\n\n本次不会修改游戏文件。",
            ["前往官网下载", "查看安装指南", "退出"])
        if choice == 0 { NSWorkspace.shared.open(URL(string: "https://smapi.io/")!) }
        if choice == 1 { NSWorkspace.shared.open(URL(string: "https://stardewvalleywiki.com/Modding:Installing_SMAPI_on_Mac")!) }
        return
    }
    if !mod.matches {
        guard ask("安装或更新星露谷养老助手？",
            "请先退出游戏。将写入 StardewHelper.dll 和 manifest.json，保留已有配置。\n\n" + mod.target.path,
            ["安装并启动", "取消"]) == 0 else { return }
        try mod.install()
    }
    if !NSWorkspace.shared.open(steamURL) {
        ask("请从 Steam 启动星露谷", "进入单人存档后按 K 打开助手。")
    }
}

let mod = Installation(root: game)
#if SELF_TEST
let test = Installation(root: fm.temporaryDirectory.appendingPathComponent(UUID().uuidString))
try test.install()
precondition(test.matches)
let config = test.target.appendingPathComponent("config.json")
try Data("{}".utf8).write(to: config)
try test.install()
let after = try Data(contentsOf: config)
precondition(after == Data("{}".utf8))
try fm.removeItem(at: test.root)
print("PASS: test install, reinstall, preserve config")
#else
if CommandLine.arguments.contains("--check") {
    print("Game: \(mod.gamePresent), SMAPI: \(mod.smapiPresent), installed: \(mod.matches)")
    for name in files { precondition(fm.fileExists(atPath: payload.appendingPathComponent(name).path)) }
} else {
    let app = NSApplication.shared
    app.setActivationPolicy(.regular)
    app.activate(ignoringOtherApps: true)
    do { try run(mod) } catch { ask("无法安装助手", error.localizedDescription) }
}
#endif
