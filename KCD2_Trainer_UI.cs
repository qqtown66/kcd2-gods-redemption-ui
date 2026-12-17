﻿using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using Forms = System.Windows.Forms;

namespace KCD2TrainerUI
{
    internal static class L
    {
        public static readonly bool IsEn = DetectEnglish();
        public static readonly string UiFont = IsEn ? "Segoe UI" : "Microsoft YaHei UI";

        private static bool DetectEnglish()
        {
            try
            {
                string cfg = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "language.txt");
                if (File.Exists(cfg))
                {
                    string v = File.ReadAllText(cfg).Trim().ToLowerInvariant();
                    if (v.StartsWith("en")) return true;
                    if (v.StartsWith("zh") || v.StartsWith("cn")) return false;
                }
            }
            catch { }
            try
            {
                string ui = System.Globalization.CultureInfo.CurrentUICulture.Name.ToLowerInvariant();
                return !ui.StartsWith("zh");
            }
            catch { return true; }
        }

        private static readonly Dictionary<string, string> EnMap = new Dictionary<string, string>
        {
            { "启动游戏失败:\n", "Failed to launch game:\n" },
            { "天国：拯救2 F5修改器", "KCD2 F5 Trainer" },
            { "天国：拯救2 修改器界面已经在后台运行中。\n请按 F5 呼出，或查看系统托盘图标。", "KCD2 F5 Trainer is already running in the background.\nPress F5 to open it, or check the system tray icon." },
            { "提示", "Notice" },
            { "天国：拯救2 修改器面板", "KCD2 Mod Trainer (F5)" },
            { "⚔  天国：拯救2  ·  便捷修改器", "⚔  KCD2  ·  God's Redemption & Trainer" },
            { "基于内置 Cheat 模组  •  不影响 Steam 成就", "Powered by Cheat Mod  •  Steam Achievements Safe" },
            { "隐藏界面 (F5 / Esc)", "Hide (F5 / Esc)" },
            { "直按快捷键保留: F1 超级冲刺 | F2 浮空 | F3 无敌(长按关) | F4 隐身(长按关)", "Hotkeys: F1 Super Sprint | F2 Levitate | F3 God Mode (Hold Off) | F4 Stealth (Hold Off)" },
            { "战斗急救", "Combat" },
            { "潜行存档", "World & Cam" },
            { "物资成长", "Items & RPG" },
            { "时间天气", "Time & Sky" },
            { "趣味玩法", "God & Fun" },
            { "点击功能后保持面板开启", "Keep panel open after clicking" },
            { "复制Steam自启项", "Copy Steam Launch Opt" },
            { "已复制 Steam 启动项，粘贴到游戏属性即可随 Steam 自启", "Steam launch option copied! Paste into Steam -> Properties -> Launch Options." },
            { "启动游戏", "Launch Game" },
            { "正在通过 Steam 启动天国：拯救2...", "Launching KCD2 via Steam..." },
            { "启动失败: ", "Launch failed: " },
            { "按 F5 / Esc 隐藏并回到游戏", "Press F5 / Esc to hide and return to game" },
            { "生命与状态急救", "Health & Recovery" },
            { "❤ 一键满血 & 状态全满 (止血/治伤/满耐/满饱食)", "❤ Full Heal & Restore (HP / Stamina / Hunger / Bleeding)" },
            { "▶ 开启自动回血回状态 (+5/秒)", "▶ Auto-Heal ON (+5/sec)" },
            { "⏹ 关闭自动恢复", "⏹ Auto-Heal OFF" },
            { "武器攻击力提升 (不改四大基础属性)", "Weapon Damage Boost (Base Stats Untouched)" },
            { "提示: 使用前请勿把准星正对着 NPC，以免误加到对方身上", "Tip: Do not aim directly at an NPC when toggling buffs." },
            { "⚔ 武器 2× 伤害+攻速 (减半耗耐)", "⚔ 2× Weapon DMG & Speed (Half Stamina)" },
            { "取消 2× 增伤", "Disable 2× Boost" },
            { "⚡ 武器 4× 伤害+攻速 (1/4耗耐)", "⚡ 4× Weapon DMG & Speed (1/4 Stamina)" },
            { "取消 4× 增伤", "Disable 4× Boost" },
            { "🗡 纯粹 2× 武器攻击力 (不改攻速与耗耐)", "🗡 Pure 2× Weapon DMG Only" },
            { "👊 空手一拳超人 (1000×拳伤)", "👊 One-Punch Mode (1000× Unarmed)" },
            { "取消一拳", "Disable One-Punch" },
            { "○ 当前状态：未开启（武器/护甲按原版掉耐久，鞋子已全局免磨）", "○ Status: OFF (Normal durability loss)" },
            { "🛡 开启装备永不磨损 (0 损耗)", "🛡 Unbreakable Gear ON (0 Wear)" },
            { "已开启装备永不磨损", "Unbreakable Gear enabled" },
            { "取消永不磨损", "Unbreakable Gear OFF" },
            { "已恢复正常装备磨损", "Normal gear wear restored" },
            { "装备永不磨损 (彻底告别掉耐久)", "Unbreakable Gear (Zero Durability Loss)" },
            { "秒杀与整备 (含原 F9 / F10 功能)", "Instant Kill & Quick Prep" },
            { "💀 秒杀准星目标 (原 F9)", "💀 Kill Target (Crosshair)" },
            { "💥 范围秒杀周围敌人 (原 F10)", "💥 Kill Nearby Enemies (AoE)" },
            { "🧰 无损修装备(发4种修理包×5)", "🧰 Repair Kits ×5 (All 4 Types)" },
            { "发放护甲匠/铁匠/裁缝/鞋匠修理包各5个 (不脱衣/不毁套装)", "Added 5× Armorer / Blacksmith / Tailor / Cobbler kits" },
            { "🧼 一键洗净血迹与泥巴", "🧼 Clean Blood & Dirt" },
            { "🎯 开启弓/弩准星", "🎯 Bow / Crossbow Crosshair ON" },
            { "关闭弓/弩准星", "Crosshair OFF" },
            { "存档功能 (含原 F5 快捷存档)", "Saving" },
            { "💾 随时免费快速存档 (不消耗救世干酒)", "💾 Free Quick Save (No Schnapps)" },
            { "开启菜单免酒随时存档", "Unlimited Menu Save ON" },
            { "恢复原版存档限制", "Restore Vanilla Save" },
            { "偷窃、洗白与魅力", "Stealth, Launder & Charisma" },
            { "🏷 洗白背包全部赃物 (⚠已穿赃物会卸下)", "🏷 Clear Stolen Tag (⚠ Unequips stolen gear)" },
            { "注意：洗白赃物会重建带红手印的物品。\n如果你身上或红/绿/黄套装里正穿着刚偷/扒来的【赃物】，它们会被卸下并移出套装（合法装备不受影响）。\n\n建议：扒完装备先洗白，再穿到身上存套装！\n确定现在洗白背包里的赃物吗？", "Note: Clearing stolen tags rebuilds stolen items.\nEquipped stolen items will be unequipped (legal gear is unaffected).\n\nProceed to clear stolen tags in inventory?" },
            { "✨ 一键魅力拉满 (原地洗澡+魅力增益，不脱衣)", "✨ Max Charisma & Instant Bath" },
            { "🔓 跳过撬锁 (免开锁器)", "🔓 Skip Lockpicking" },
            { "🖐 跳过扒窃小游戏", "🖐 Skip Pickpocketing" },
            { "地图、传送、马匹与视角", "Map, Horse & Third-Person Camera" },
            { "🗺 点亮全地图迷雾", "🗺 Reveal Full Map" },
            { "🚩 传送到地图红旗标记点", "🚩 Teleport to Waypoint" },
            { "🐎 当前骑乘马占为己有", "🐎 Claim Current Horse" },
            { "🐎 召唤马匹到身边", "🐎 Teleport Horse to Me" },
            { "🧼 一键洗干净马匹", "🧼 Wash Horse" },
            { "👻 切换穿墙模式", "👻 Toggle No-Clip" },
            { "添加格罗申", "Add Groschen" },
            { "请输入正整数金额", "Enter a positive integer amount" },
            { "金钱、负重与经验倍率", "Money, Carry Weight & XP" },
            { "+1000 钱", "+1,000 Gr." },
            { "+5000 钱", "+5,000 Gr." },
            { "+50000 钱", "+50,000 Gr." },
            { "🎒 负重 +100磅/力量", "🎒 Carry Weight +100/STR" },
            { "恢复正常负重", "Normal Weight" },
            { "经验 +200%", "XP +200%" },
            { "经验 +500%", "XP +500%" },
            { "恢复经验 1×", "Normal XP (1×)" },
            { "常用神药与补给一键刷取", "Quick Potions & Supplies" },
            { "🧪 金盏花回血药 ×5", "🧪 Marigold Decoction ×5" },
            { "💊 消化药剂(解毒) ×5", "💊 Digestive Potion ×5" },
            { "🍷 救世干酒 ×5", "🍷 Saviour Schnapps ×5" },
            { "😴 亨利催眠药剂 ×5", "😴 Henry's Lullaby ×5" },
            { "☠ 亨利祸根剧毒 ×5", "☠ Henry's Bane Poison ×5" },
            { "🔑 开锁器 ×20", "🔑 Lockpicks ×20" },
            { "🩹 绷带 ×10", "🩹 Bandages ×10" },
            { "🍯 蜂蜜 ×10", "🍯 Honey ×10" },
            { "输入物品名或英文ID", "Item name or GUID" },
            { "刷取", "Add" },
            { "请输入物品名称关键词", "Enter an item name or keyword" },
            { "strength | 力量", "strength | Strength" },
            { "agility | 敏捷", "agility | Agility" },
            { "vitality | 活力", "vitality | Vitality" },
            { "speech | 口才", "speech | Speech" },
            { "设属性", "Set Stat" },
            { "属性等级范围 1~30", "Stat level range: 1–30" },
            { "lockpicking | 撬锁", "lockpicking | Lockpicking" },
            { "thievery | 偷窃", "thievery | Thievery" },
            { "stealth | 潜行", "stealth | Stealth" },
            { "fencing | 作战", "fencing | Warfare" },
            { "weapon_sword | 刀剑", "weapon_sword | Swords" },
            { "heavy_weapons | 重武器", "heavy_weapons | Heavy Weapons" },
            { "marksmanship | 射击", "marksmanship | Marksmanship" },
            { "craftsmanship | 工艺(打铁)", "craftsmanship | Craftsmanship" },
            { "alchemy | 炼金", "alchemy | Alchemy" },
            { "horse_riding | 骑术", "horse_riding | Horsemanship" },
            { "houndmaster | 驯犬", "houndmaster | Houndmaster" },
            { "survival | 生存", "survival | Survival" },
            { "设技能", "Set Skill" },
            { "技能等级范围 1~30", "Skill level range: 1–30" },
            { "搜索刷物品 & 属性技能设定", "Item Spawner & Stats / Skills" },
            { "注意: 玩家基础属性和技能调高后无法降低 (最高 30 级)", "Note: Base stats/skills cannot be lowered once raised (max 30)." },
            { "游戏时间控制", "Time Control" },
            { "⏩ 快进 1 小时", "⏩ +1 Hour" },
            { "⏩ 快进 6 小时", "⏩ +6 Hours" },
            { "⏩ 快进 12 小时", "⏩ +12 Hours" },
            { "时间流速 (游戏默认 15:1，即现实1分钟=游戏15分钟)", "Time Speed (Default 15:1)" },
            { "默认流速 (15:1)", "Default (15:1)" },
            { "同步现实 (1:1)", "Real-Time (1:1)" },
            { "极速流逝 (120:1)", "Fast Forward (120:1)" },
            { "⏸ 冻结昼夜时间 (0)", "⏸ Freeze Time (0)" },
            { "天气即时切换", "Weather Control" },
            { "☀ 晴朗无云", "☀ Clear" },
            { "⛅ 少云晴天", "⛅ Partly Cloudy" },
            { "☁ 阴天无雨", "☁ Overcast" },
            { "🌧 阵雨天气", "🌧 Light Rain" },
            { "🌫 浓雾细雨", "🌫 Fog & Drizzle" },
            { "⛈ 暴风雨", "⛈ Thunderstorm" },
            { "例如: cheat_find_items any:sword", "e.g. cheat_find_items any:sword" },
            { "执行", "Run" },
            { "自定义控制台指令 (兜底)", "Custom Console Command" },
            { "屠城超人模式", "Superman Slaughter Mode" },
            { "开启后：所有攻击挥空/被格挡照样前方一击致命 + 物理击飞，攻击与挨打零体力消耗", "All attacks one-shot & ragdoll-launch enemies ahead (even if blocked), zero stamina cost." },
            { "🔥 开启屠城超人", "🔥 Superman ON" },
            { "🔄 恢复正常战斗", "🔄 Normal Combat" },
            { "○ 剑气状态：未开启", "○ Sword Qi: OFF" },
            { "⚔ 开启挥剑剑气 (远程斩杀)", "⚔ Sword Qi ON (27m Slash)" },
            { "已开启挥剑剑气", "Sword Qi enabled" },
            { "关闭剑气", "Sword Qi OFF" },
            { "已关闭挥剑剑气", "Sword Qi disabled" },
            { "剑气纵横 (挥剑射出炽烈剑气，命中即死)", "Sword Qi Wave (27m Fiery Crescent)" },
            { "挥剑/攻击时朝准星方向射出一道约 27 米的月牙火花剑气，贯穿路径上所有目标，命中即死并溅血击退", "Swinging fires a 27m piercing crescent wave toward crosshair — instant kill & knockback." },
            { "○ 雷电斩状态：未开启", "○ Lightning Slash: OFF" },
            { "⚡ 开启雷电斩 (三态雷剑气+天雷处决)", "⚡ Lightning Slash ON" },
            { "已开启雷电斩", "Lightning Slash enabled" },
            { "关闭雷电斩", "Lightning Slash OFF" },
            { "已关闭雷电斩", "Lightning Slash disabled" },
            { "雷霆万钧 · 雷电斩 (完挥后三态雷剑气 + 1血禁锢 + 天雷处决)", "Lightning Slash (3-Form Arc + Root + Smite)" },
            { "完成挥刀后随机挥出左斜月牙 / 右斜月牙 / 十字×字雷电剑气，命中先扣至1血并禁锢定身，随后天雷降临处决！", "Swings unleash random left/right/cross lightning waves that root enemies at 1 HP, then smite them from above." },
            { "○ 上帝救赎状态：未开启", "○ God's Redemption: OFF" },
            { "✝ 开启上帝救赎 (圣光收尸+护主秒杀)", "✝ God's Redemption ON" },
            { "已开启上帝救赎", "God's Redemption enabled" },
            { "关闭上帝救赎", "God's Redemption OFF" },
            { "已关闭上帝救赎", "God's Redemption disabled" },
            { "✝ 上帝救赎 (死后10秒圣光升天清理 + 长按Q审判圣光)", "✝ God's Redemption (A1 Ascension + Hold Q A2 Beam)" },
            { "1) 敌人/动物死后10秒圣光超度并永久剥落战利品；2) 长按 Q 召唤审判上帝发射圣光（不独占Q键，E键正常交互），击中敌人空中张开腿脚翻滚3圈落地！", "1) Corpses & animals ascend 10s after death and drop persistent loot (incl. meat/antlers/fangs); 2) Hold Q to summon Judgment Beam (non-exclusive Q, normal E) launching enemies in 3-flip ragdolls!" },
            { "🎬 短视频拍摄演出 (鬼畜转圈 · 固定机位 · 摆拍)", "🎬 Filming & Showcase Tools (360° Spin · Orbit · Stage)" },
            { "开启后仅旋转亨利模型与上帝圣光（360° 同步大风车），W/A/S/D 移动与鼠标转向 100% 正常操控，不晕镜头！可边跑边转，按 End 还可锁定自由环绕机位。", "Spins Henry + Holy Beam 360° together while keeping WASD & mouse steering 100% normal. Press End in TPV for fixed orbit camera!" },
            { "🌀 开启鬼畜转圈 (1.35圈/秒)", "🌀 360° Spin ON (1.35 rev/s)" },
            { "⏹ 停止转圈", "⏹ Stop Spin" },
            { "⚔ 一键刷 10 强盗摆拍", "⚔ Spawn 10 Bandits" },
            { "🛡 召唤 3 名满甲友军骑士", "🛡 Summon 3 Ally Knights" },
            { "已召唤 3 名友军骑士助战", "Summoned 3 armored ally knights" },
            { "⚔ 刷出 5 名敌对强盗", "⚔ Spawn 5 Hostile Bandits" },
            { "已在前方刷出 5 名敌对强盗", "Spawned 5 hostile bandits ahead" },
            { "🧹 清理所有召唤的 NPC", "🧹 Clear Summoned NPCs" },
            { "已清理召唤的 NPC", "Cleared summoned NPCs" },
            { "👥 召唤“兄弟连” / 大混战模拟器", "👥 Skirmish Spawner (Allies & Bandits)" },
            { "随时在身边召唤友军骑士助战，或在前方刷出强盗开启中世纪大混战！", "Summon armored ally knights or spawn hostile bandits ahead for instant battles." },
            { "随身黑科技 & 懒人神器", "Quality of Life" },
            { "📦 原地打开私人储物箱", "📦 Open Personal Stash" },
            { "🐴 原地打开马鞍袋背包", "🐴 Open Horse Inventory" },
            { "🍎 食物永不变质保鲜", "🍎 No Food Spoilage" },
            { "恢复食物腐烂", "Normal Food Decay" },
            { "😇 好声望 10× / 坏声望归 0", "😇 10× Good Rep / 0 Bad Rep" },
            { "恢复正常声望", "Normal Reputation" },
            { "超能力变身 & 极速神行", "Superpowers & Speed" },
            { "⚡ 2× 神行", "⚡ 2× Speed" },
            { "⚡ 4× 飞奔", "⚡ 4× Speed" },
            { "⚡ 10× 闪电侠", "⚡ 10× Flash" },
            { "恢复正常移动速度", "Normal Speed" },
            { "🦸 临时全能超人 (全能力100)", "🦸 Max All Stats (100)" },
            { "取消全能超人", "Disable Max Stats" },
            { "💨 原力前冲模式开关", "💨 Toggle Force Dash" },
            { "🐎 神马暴走 (先瞄准马匹)", "🐎 Turbo Horse (Aim at Horse)" },
            { "免喝药直享神药 Buff", "Instant Potion Buffs" },
            { "🦉 夜枭夜视 (黑夜变白昼)", "🦉 Nighthawk Vision" },
            { "🎭 吟游诗人 (口才暴涨)", "🎭 Bard (Speech Boost)" },
            { "🐾 猫步潜行", "🐾 Padfoot (Stealth)" },
            { "🐺 伊索防兽", "🐺 Aesop (Calm Animals)" },
            { "🍺 瞬间醒酒", "🍺 Instant Sober" },
            { "输入 NPC 英文名 (如 bara)", "NPC name (e.g. bara)" },
            { "拉到身边", "Pull Here" },
            { "请输入 NPC 名称", "Enter an NPC name" },
            { "瞬移过去", "Teleport To" },
            { "生物召唤、NPC 传送 & 奇幻滤镜", "Animals, NPC Teleport & Visual Filters" },
            { "原地召唤动物/生物 (练箭、整活、刷肉用):", "Spawn animals nearby (great for hunting / A1 loot tests):" },
            { "🐺 刷野狼", "🐺 Wolf" },
            { "🐗 刷野猪", "🐗 Boar" },
            { "🦌 刷雄鹿", "🦌 Red Stag" },
            { "🐄 刷奶牛", "🐄 Cow" },
            { "🐑 刷绵羊", "🐑 Sheep" },
            { "🐎 刷匹马", "🐎 Horse" },
            { "🎬 隐藏 HUD (纯享截图)", "🎬 Hide HUD" },
            { "📺 恢复 HUD 显示", "📺 Show HUD" },
            { "🌙 梦幻月夜", "🌙 Dream Moon" },
            { "✨ 迷幻梦境", "✨ Lucid Dream" },
            { "🔥 末日火海", "🔥 Inferno Filter" },
            { "操作确认", "Confirm Action" },
            { "● 当前状态：已开启（武器 / 盾牌 / 护甲 / 鞋子 0 损耗）", "● Status: ON (0 wear on weapons, shields & armor)" },
            { "● 剑气状态：已开启（挥剑射出 27 米穿透剑气，命中即死）", "● Sword Qi: ON (27m piercing crescent wave)" },
            { "● 雷电斩状态：已开启（完挥随机三态雷剑气 + 1血禁锢乌云法阵 + 天雷处决）", "● Lightning Slash: ON (3-form wave + root + smite)" },
            { "● 上帝救赎状态：已开启（10秒圣光收尸升天 + 逆风3轮圣光护主）", "● God's Redemption: ON (10s Ascension + Hold Q Beam)" },
            { "● 游戏已连接", "● Game Connected" },
            { "○ 未检测到游戏", "○ Game Not Detected" },
            { "已执行: ", "Executed: " },
            { "未检测到 KingdomCome.exe，请先启动游戏！", "KingdomCome.exe not detected — please launch the game first!" },
            { "发送失败: ", "Send failed: " },
            { "天国：拯救2 F5修改器 (按 F5 呼出)", "KCD2 F5 Trainer (Press F5)" },
            { "显示 / 隐藏面板 (F5)", "Show / Hide Panel (F5)" },
            { "退出修改器", "Exit Trainer" },
            { "第三人称滚轮监听启动失败", "Failed to start TPV mouse-wheel hook" },
            { "🎥 自由环绕固定机位 (End)", "🎥 Free-Look Orbit Camera (End)" },
            { "在第三人称下切换 KCD2_TPVCamera 自由环绕模式（快捷键 End）：开启后镜头固定不随亨利旋转，方便拍鬼畜转圈！", "Toggles KCD2_TPVCamera Free-Look Orbit (End): locks camera angle while Henry & God spin 360°!" },
            { "未检测到游戏窗口", "Game window not found" },
            { "已切换第三人称自由环绕固定机位 (End)", "Toggled Third-Person Orbit Camera (End)" },
            { "游戏未获得焦点或输入失败，请重试", "Game window not focused — please try again" },
            { "第三人称 · 滚轮调距", "Third-Person (Wheel Zoom)" },
            { "切回第一人称", "First-Person View" },
            { "向上滚动拉近，向下滚动拉远。关闭面板后生效。", "Scroll wheel up/down to zoom in/out after closing panel." },
            { "恢复第一人称，停止滚轮调距", "Restore First-Person View & stop wheel zoom" },
            { "已发送第三人称切换请求", "Switched to Third-Person View" },
            { "已发送第一人称切换请求", "Switched to First-Person View" },
        };

        public static string T(string zh)
        {
            if (!IsEn || string.IsNullOrEmpty(zh)) return zh;
            string en;
            return EnMap.TryGetValue(zh, out en) ? en : zh;
        }
    }


    public class Program
    {
        private static Mutex _mutex;

        [STAThread]
        public static void Main(string[] args)
        {
            bool steamLaunchMode = false;
            string gameExePath = null;
            List<string> gameArgs = new List<string>();

            if (args != null && args.Length > 0 && args[0] == "--launch")
            {
                steamLaunchMode = true;
                if (args.Length >= 2)
                {
                    gameExePath = args[1];
                    for (int i = 2; i < args.Length; i++)
                    {
                        gameArgs.Add(QuoteArgIfNeeded(args[i]));
                    }
                }
            }

            Process launchedGame = null;
            if (steamLaunchMode && !string.IsNullOrEmpty(gameExePath))
            {
                try
                {
                    ProcessStartInfo psi = new ProcessStartInfo();
                    psi.FileName = gameExePath;
                    psi.Arguments = string.Join(" ", gameArgs.ToArray());
                    psi.UseShellExecute = false;
                    launchedGame = Process.Start(psi);
                }
                catch (Exception ex)
                {
                    Forms.MessageBox.Show(L.T("启动游戏失败:\n") + ex.Message, L.T("天国：拯救2 F5修改器"),
                        Forms.MessageBoxButtons.OK, Forms.MessageBoxIcon.Error);
                    return;
                }
            }

            bool createdNew;
            _mutex = new Mutex(true, "KCD2_Cheat_F5_UI_SingleInstance", out createdNew);
            if (!createdNew)
            {
                if (!steamLaunchMode)
                {
                    Forms.MessageBox.Show(L.T("天国：拯救2 修改器界面已经在后台运行中。\n请按 F5 呼出，或查看系统托盘图标。"), L.T("提示"),
                        Forms.MessageBoxButtons.OK, Forms.MessageBoxIcon.Information);
                }
                else if (launchedGame != null)
                {
                    // Existing UI instance handles F5; keep waiting so Steam tracks game lifetime cleanly.
                    launchedGame.WaitForExit();
                }
                return;
            }

            Application app = new Application();
            app.ShutdownMode = ShutdownMode.OnExplicitShutdown;
            MainWindow win = new MainWindow(steamLaunchMode);

            if (launchedGame != null)
            {
                Thread exitWatcher = new Thread(delegate()
                {
                    try { launchedGame.WaitForExit(); }
                    catch { }
                    app.Dispatcher.BeginInvoke(new Action(delegate()
                    {
                        app.Shutdown();
                    }));
                });
                exitWatcher.IsBackground = true;
                exitWatcher.Start();
            }

            if (steamLaunchMode)
            {
                // Pre-create HWND while hidden in tray so F5 hook works immediately in-game
                new WindowInteropHelper(win).EnsureHandle();
                app.Run();
            }
            else
            {
                app.Run(win);
            }

            _mutex.ReleaseMutex();
        }

        private static string QuoteArgIfNeeded(string arg)
        {
            if (string.IsNullOrEmpty(arg)) return "\"\"";
            if (arg.IndexOf(' ') >= 0 && !(arg.StartsWith("\"") && arg.EndsWith("\"")))
                return "\"" + arg + "\"";
            return arg;
        }
    }

    public class MainWindow : Window
    {
        // Theme Colors - Medieval Dark Obsidian & Antique Gold
        private static readonly System.Windows.Media.Color BgDark = System.Windows.Media.Color.FromArgb(244, 22, 18, 14);
        private static readonly System.Windows.Media.Color BgCard = System.Windows.Media.Color.FromRgb(34, 28, 22);
        private static readonly System.Windows.Media.Color BgBtn = System.Windows.Media.Color.FromRgb(48, 39, 29);
        private static readonly System.Windows.Media.Color BgBtnHover = System.Windows.Media.Color.FromRgb(74, 58, 40);
        private static readonly System.Windows.Media.Color BgInput = System.Windows.Media.Color.FromRgb(20, 16, 12);
        private static readonly System.Windows.Media.Color GoldBright = System.Windows.Media.Color.FromRgb(216, 169, 76);
        private static readonly System.Windows.Media.Color GoldBorder = System.Windows.Media.Color.FromRgb(140, 106, 44);
        private static readonly System.Windows.Media.Color TextMain = System.Windows.Media.Color.FromRgb(242, 230, 206);
        private static readonly System.Windows.Media.Color TextMuted = System.Windows.Media.Color.FromRgb(176, 160, 134);
        private static readonly System.Windows.Media.Color AccentGreen = System.Windows.Media.Color.FromRgb(106, 186, 114);
        private static readonly System.Windows.Media.Color AccentRed = System.Windows.Media.Color.FromRgb(214, 96, 86);

        private IntPtr _hookId = IntPtr.Zero;
        private LowLevelKeyboardProc _hookProc;
        private Forms.NotifyIcon _trayIcon;
        private DispatcherTimer _statusTimer;
        private TextBlock _gameStatusText;
        private TextBlock _execStatusText;
        private CheckBox _keepOpenCheck;
        private Button _launchGameBtn;
        private bool _isSendingCommand = false;
        private DateTime _lastF5Toggle = DateTime.MinValue;
        private TextBlock _unbreakableIndicatorText;
        private Border _unbreakableIndicatorBadge;
        private TextBlock _swordQiIndicatorText;
        private Border _swordQiIndicatorBadge;
        private TextBlock _lightningIndicatorText;
        private Border _lightningIndicatorBadge;
        private TextBlock _redemptionIndicatorText;
        private Border _redemptionIndicatorBadge;
        private int _lastGamePid = 0;
        private volatile int _cachedGamePid = 0;
        private readonly uint _selfPid = (uint)Process.GetCurrentProcess().Id;
        private volatile bool _sfxWatcherRunning = false;
        private Thread _sfxThread;
        private Thread _f5FallbackThread;
        private long _sfxLogOffset = -1;
        private string _kcdLogPath;
        private string _sfxDirPath;
        private LowLatencySfxMixer _sfxMixer;

        private List<Button> _tabButtons = new List<Button>();
        private List<UIElement> _tabPages = new List<UIElement>();

        public MainWindow(bool startHidden)
        {
            InitializeWindowGeometry();
            BuildUI();
            SetupTrayIcon();
            InstallKeyboardHook();
            StartCameraControls();

            _statusTimer = new DispatcherTimer();
            _statusTimer.Interval = TimeSpan.FromSeconds(2);
            _statusTimer.Tick += delegate { UpdateGameStatus(); };
            _statusTimer.Start();
            UpdateGameStatus();

            SetupCustomSfxWatcher();

            this.PreviewKeyDown += MainWindow_PreviewKeyDown;
            this.Closing += MainWindow_Closing;

            if (startHidden)
            {
                this.Visibility = Visibility.Hidden;
            }
        }

        private void InitializeWindowGeometry()
        {
            Title = L.T("天国：拯救2 修改器面板");
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = System.Windows.Media.Brushes.Transparent;
            ResizeMode = ResizeMode.NoResize;
            Topmost = true;
            ShowInTaskbar = true;

            Rect workArea = SystemParameters.WorkArea;
            double h = Math.Max(580, Math.Min(860, Math.Round(workArea.Height * 0.76)));
            double w = Math.Max(450, Math.Min(520, Math.Round(h * 0.60)));
            Width = w;
            Height = h;
            Left = workArea.Left + (workArea.Width - Width) / 2.0;
            Top = workArea.Top + (workArea.Height - Height) / 2.0;
        }

        private void CenterWindow()
        {
            Rect workArea = SystemParameters.WorkArea;
            Left = workArea.Left + (workArea.Width - Width) / 2.0;
            Top = workArea.Top + (workArea.Height - Height) / 2.0;
        }

        private SolidColorBrush BrushOf(System.Windows.Media.Color c)
        {
            return new SolidColorBrush(c);
        }

        private void BuildUI()
        {
            Border outerFrame = new Border();
            outerFrame.Background = BrushOf(BgDark);
            outerFrame.BorderBrush = BrushOf(GoldBright);
            outerFrame.BorderThickness = new Thickness(1.5);
            outerFrame.CornerRadius = new CornerRadius(8);
            outerFrame.Padding = new Thickness(3);

            Border innerFrame = new Border();
            innerFrame.BorderBrush = BrushOf(GoldBorder);
            innerFrame.BorderThickness = new Thickness(1);
            innerFrame.CornerRadius = new CornerRadius(6);

            Grid rootGrid = new Grid();
            rootGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Header
            rootGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Hotkey notice
            rootGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Tabs
            rootGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }); // Content
            rootGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Footer

            // 1. Header Bar
            Border header = new Border();
            header.Background = new LinearGradientBrush(
                System.Windows.Media.Color.FromRgb(42, 33, 23),
                System.Windows.Media.Color.FromRgb(24, 19, 14),
                90);
            header.BorderBrush = BrushOf(GoldBorder);
            header.BorderThickness = new Thickness(0, 0, 0, 1);
            header.CornerRadius = new CornerRadius(5, 5, 0, 0);
            header.Padding = new Thickness(14, 10, 10, 10);
            header.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
            {
                if (e.ButtonState == MouseButtonState.Pressed) DragMove();
            };

            Grid headerGrid = new Grid();
            headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel titleStack = new StackPanel();
            TextBlock titleText = new TextBlock();
            titleText.Text = L.T("⚔  天国：拯救2  ·  便捷修改器");
            titleText.FontFamily = new System.Windows.Media.FontFamily(L.UiFont);
            titleText.FontSize = 15;
            titleText.FontWeight = FontWeights.Bold;
            titleText.Foreground = BrushOf(GoldBright);

            TextBlock subText = new TextBlock();
            subText.Text = L.T("基于内置 Cheat 模组  •  不影响 Steam 成就");
            subText.FontFamily = new System.Windows.Media.FontFamily(L.UiFont);
            subText.FontSize = 11;
            subText.Foreground = BrushOf(TextMuted);
            subText.Margin = new Thickness(0, 2, 0, 0);

            titleStack.Children.Add(titleText);
            titleStack.Children.Add(subText);
            Grid.SetColumn(titleStack, 0);
            headerGrid.Children.Add(titleStack);

            StackPanel winBtns = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Top };
            Button hideBtn = CreateHeaderIconButton("✕", L.T("隐藏界面 (F5 / Esc)"));
            hideBtn.Click += delegate { HideOverlayAndReturnToGame(); };
            winBtns.Children.Add(hideBtn);
            Grid.SetColumn(winBtns, 1);
            headerGrid.Children.Add(winBtns);

            header.Child = headerGrid;
            Grid.SetRow(header, 0);
            rootGrid.Children.Add(header);

            // 2. F1-F4 Status Banner
            Border banner = new Border();
            banner.Background = BrushOf(System.Windows.Media.Color.FromRgb(28, 23, 18));
            banner.BorderBrush = BrushOf(System.Windows.Media.Color.FromRgb(64, 52, 36));
            banner.BorderThickness = new Thickness(0, 0, 0, 1);
            banner.Padding = new Thickness(12, 6, 12, 6);

            TextBlock bannerText = new TextBlock();
            bannerText.Text = L.T("直按快捷键保留: F1 超级冲刺 | F2 浮空 | F3 无敌(长按关) | F4 隐身(长按关)");
            bannerText.FontFamily = new System.Windows.Media.FontFamily(L.UiFont);
            bannerText.FontSize = 10.5;
            bannerText.Foreground = BrushOf(GoldBright);
            bannerText.TextWrapping = TextWrapping.Wrap;
            banner.Child = bannerText;
            Grid.SetRow(banner, 1);
            rootGrid.Children.Add(banner);

            // 3. Category Tabs (5 Categories)
            Grid tabBar = new Grid();
            tabBar.Margin = new Thickness(10, 10, 10, 4);
            string[] tabNames = new string[] { L.T("战斗急救"), L.T("潜行存档"), L.T("物资成长"), L.T("时间天气"), L.T("趣味玩法") };
            for (int i = 0; i < tabNames.Length; i++)
            {
                tabBar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                Button tb = CreateTabButton(tabNames[i], i);
                Grid.SetColumn(tb, i);
                tabBar.Children.Add(tb);
                _tabButtons.Add(tb);
            }
            Grid.SetRow(tabBar, 2);
            rootGrid.Children.Add(tabBar);

            // 4. Tab Pages Container
            Grid pageHost = new Grid { Margin = new Thickness(10, 4, 10, 6) };
            UIElement page1 = WrapScroll(BuildCombatPage());
            UIElement page2 = WrapScroll(BuildStealthSavePage());
            UIElement page3 = WrapScroll(BuildItemsStatsPage());
            UIElement page4 = WrapScroll(BuildWorldTimePage());
            UIElement page5 = WrapScroll(BuildFunPage());

            _tabPages.Add(page1);
            _tabPages.Add(page2);
            _tabPages.Add(page3);
            _tabPages.Add(page4);
            _tabPages.Add(page5);

            foreach (UIElement p in _tabPages) pageHost.Children.Add(p);
            Grid.SetRow(pageHost, 3);
            rootGrid.Children.Add(pageHost);

            SwitchTab(0);

            // 5. Footer
            Border footer = new Border();
            footer.Background = BrushOf(System.Windows.Media.Color.FromRgb(25, 20, 15));
            footer.BorderBrush = BrushOf(GoldBorder);
            footer.BorderThickness = new Thickness(0, 1, 0, 0);
            footer.CornerRadius = new CornerRadius(0, 0, 5, 5);
            footer.Padding = new Thickness(12, 8, 12, 10);

            StackPanel footerStack = new StackPanel();

            Grid footerTop = new Grid();
            footerTop.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            footerTop.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _keepOpenCheck = new CheckBox();
            _keepOpenCheck.Content = L.T("点击功能后保持面板开启");
            _keepOpenCheck.IsChecked = true;
            _keepOpenCheck.Foreground = BrushOf(TextMain);
            _keepOpenCheck.FontFamily = new System.Windows.Media.FontFamily(L.UiFont);
            _keepOpenCheck.FontSize = 11.5;
            _keepOpenCheck.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(_keepOpenCheck, 0);
            footerTop.Children.Add(_keepOpenCheck);

            StackPanel footerRightBtns = new StackPanel { Orientation = Orientation.Horizontal };
            Button copySteamArgBtn = CreateActionButton(L.T("复制Steam自启项"), false);
            copySteamArgBtn.Padding = new Thickness(8, 4, 8, 4);
            copySteamArgBtn.FontSize = 10.5;
            copySteamArgBtn.Margin = new Thickness(0, 0, 6, 0);
            copySteamArgBtn.Click += delegate
            {
                string exePath = System.Reflection.Assembly.GetExecutingAssembly().Location;
                string launchStr = "\"" + exePath + "\" --launch %command% -devmode";
                Clipboard.SetText(launchStr);
                SetStatus(L.T("已复制 Steam 启动项，粘贴到游戏属性即可随 Steam 自启"), false);
            };
            footerRightBtns.Children.Add(copySteamArgBtn);

            _launchGameBtn = CreateActionButton(L.T("启动游戏"), false);
            _launchGameBtn.Padding = new Thickness(10, 4, 10, 4);
            _launchGameBtn.FontSize = 10.5;
            _launchGameBtn.Visibility = Visibility.Collapsed;
            _launchGameBtn.Click += delegate
            {
                try
                {
                    Process.Start("steam://rungameid/1771300");
                    SetStatus(L.T("正在通过 Steam 启动天国：拯救2..."), false);
                }
                catch (Exception ex)
                {
                    SetStatus(L.T("启动失败: ") + ex.Message, true);
                }
            };
            footerRightBtns.Children.Add(_launchGameBtn);
            Grid.SetColumn(footerRightBtns, 1);
            footerTop.Children.Add(footerRightBtns);
            footerStack.Children.Add(footerTop);

            Grid statusGrid = new Grid { Margin = new Thickness(0, 6, 0, 0) };
            statusGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            statusGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            _gameStatusText = new TextBlock();
            _gameStatusText.FontFamily = new System.Windows.Media.FontFamily(L.UiFont);
            _gameStatusText.FontSize = 11;
            _gameStatusText.Margin = new Thickness(0, 0, 10, 0);
            Grid.SetColumn(_gameStatusText, 0);
            statusGrid.Children.Add(_gameStatusText);

            _execStatusText = new TextBlock();
            _execStatusText.FontFamily = new System.Windows.Media.FontFamily(L.UiFont);
            _execStatusText.FontSize = 11;
            _execStatusText.Foreground = BrushOf(TextMuted);
            _execStatusText.TextTrimming = TextTrimming.CharacterEllipsis;
            _execStatusText.Text = L.T("按 F5 / Esc 隐藏并回到游戏");
            Grid.SetColumn(_execStatusText, 1);
            statusGrid.Children.Add(_execStatusText);

            footerStack.Children.Add(statusGrid);
            footer.Child = footerStack;
            Grid.SetRow(footer, 4);
            rootGrid.Children.Add(footer);

            innerFrame.Child = rootGrid;
            outerFrame.Child = innerFrame;
            Content = outerFrame;
        }

        private UIElement WrapScroll(UIElement content)
        {
            ScrollViewer sv = new ScrollViewer();
            sv.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
            sv.HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
            sv.Padding = new Thickness(0, 0, 4, 0);
            sv.Content = content;
            return sv;
        }

        private UIElement BuildCombatPage()
        {
            StackPanel stack = new StackPanel();

            stack.Children.Add(CreateSectionCard(L.T("生命与状态急救"), new UIElement[] {
                CreateCommandButton(L.T("❤ 一键满血 & 状态全满 (止血/治伤/满耐/满饱食)"), "cheat_add_buff_heal", true),
                CreateTwoColRow(
                    CreateCommandButton(L.T("▶ 开启自动回血回状态 (+5/秒)"), "cheat_set_regen enable:true state:all amount:5", false),
                    CreateCommandButton(L.T("⏹ 关闭自动恢复"), "cheat_set_regen enable:false state:all", false)
                )
            }));

            stack.Children.Add(CreateSectionCard(L.T("武器攻击力提升 (不改四大基础属性)"), new UIElement[] {
                CreateHint(L.T("提示: 使用前请勿把准星正对着 NPC，以免误加到对方身上")),
                CreateTwoColRow(
                    CreateCommandButton(L.T("⚔ 武器 2× 伤害+攻速 (减半耗耐)"), "cheat_add_buff exact:cheat_offence_1", true),
                    CreateCommandButton(L.T("取消 2× 增伤"), "cheat_remove_buff exact:cheat_offence_1", false)
                ),
                CreateTwoColRow(
                    CreateCommandButton(L.T("⚡ 武器 4× 伤害+攻速 (1/4耗耐)"), "cheat_add_buff exact:cheat_offence_2", false),
                    CreateCommandButton(L.T("取消 4× 增伤"), "cheat_remove_buff exact:cheat_offence_2", false)
                ),
                CreateCommandButton(L.T("🗡 纯粹 2× 武器攻击力 (不改攻速与耗耐)"), "cheat_add_buff exact:e87bf450-36ae-4c37-a01c-1ff2a141cb83", false),
                CreateTwoColRow(
                    CreateCommandButton(L.T("👊 空手一拳超人 (1000×拳伤)"), "cheat_add_buff exact:42aa256e-3fa0-40af-969f-d4d92a103f8e", false),
                    CreateCommandButton(L.T("取消一拳"), "cheat_remove_buff exact:cheat_1punch", false)
                )
            }));

            // Unbreakable Gear Card with Status Indicator
            _unbreakableIndicatorBadge = new Border();
            _unbreakableIndicatorBadge.Background = BrushOf(System.Windows.Media.Color.FromRgb(26, 22, 18));
            _unbreakableIndicatorBadge.BorderBrush = BrushOf(System.Windows.Media.Color.FromRgb(82, 68, 44));
            _unbreakableIndicatorBadge.BorderThickness = new Thickness(1);
            _unbreakableIndicatorBadge.CornerRadius = new CornerRadius(4);
            _unbreakableIndicatorBadge.Padding = new Thickness(8, 4, 8, 4);

            _unbreakableIndicatorText = new TextBlock();
            _unbreakableIndicatorText.Text = L.T("○ 当前状态：未开启（武器/护甲按原版掉耐久，鞋子已全局免磨）");
            _unbreakableIndicatorText.FontFamily = new System.Windows.Media.FontFamily(L.UiFont);
            _unbreakableIndicatorText.FontSize = 11;
            _unbreakableIndicatorText.Foreground = BrushOf(TextMuted);
            _unbreakableIndicatorBadge.Child = _unbreakableIndicatorText;

            Button unbreakableOnBtn = CreateActionButton(L.T("🛡 开启装备永不磨损 (0 损耗)"), true);
            unbreakableOnBtn.ToolTip = "cheat_unbreakable_on";
            unbreakableOnBtn.Click += delegate
            {
                SendCommands(new string[] { "cheat_unbreakable_on" }, L.T("已开启装备永不磨损"), delegate
                {
                    SetUnbreakableIndicator(true);
                });
            };

            Button unbreakableOffBtn = CreateActionButton(L.T("取消永不磨损"), false);
            unbreakableOffBtn.ToolTip = "cheat_unbreakable_off";
            unbreakableOffBtn.Click += delegate
            {
                SendCommands(new string[] { "cheat_unbreakable_off" }, L.T("已恢复正常装备磨损"), delegate
                {
                    SetUnbreakableIndicator(false);
                });
            };

            stack.Children.Add(CreateSectionCard(L.T("装备永不磨损 (彻底告别掉耐久)"), new UIElement[] {
                _unbreakableIndicatorBadge,
                CreateTwoColRow(unbreakableOnBtn, unbreakableOffBtn)
            }));

            stack.Children.Add(CreateSectionCard(L.T("秒杀与整备 (含原 F9 / F10 功能)"), new UIElement[] {
                CreateTwoColRow(
                    CreateCommandButton(L.T("💀 秒杀准星目标 (原 F9)"), "cheat_kill", false),
                    CreateCommandButton(L.T("💥 范围秒杀周围敌人 (原 F10)"), "cheat_mass_kill", false)
                ),
                CreateTwoColRow(
                    CreateMultiCommandButton(L.T("🧰 无损修装备(发4种修理包×5)"), new string[] {
                        "cheat_add_item exact:167eb312-0e9d-4c2f-8ce3-56c32f5a84cb amount:5",
                        "cheat_add_item exact:c707733a-c0a7-4f02-b684-9392b0b15b83 amount:5",
                        "cheat_add_item exact:9f7a0c0a-6458-4622-9cc5-2f4dd4898b50 amount:5",
                        "cheat_add_item exact:85310d06-2845-46ee-be8f-295503b35035 amount:5"
                    }, true, L.T("发放护甲匠/铁匠/裁缝/鞋匠修理包各5个 (不脱衣/不毁套装)")),
                    CreateCommandButton(L.T("🧼 一键洗净血迹与泥巴"), "cheat_wash", false)
                ),
                CreateTwoColRow(
                    CreateCommandButton(L.T("🎯 开启弓/弩准星"), "wh_pl_showfirecursor = 1", false),
                    CreateCommandButton(L.T("关闭弓/弩准星"), "wh_pl_showfirecursor = 0", false)
                )
            }));

            return stack;
        }

        private UIElement BuildStealthSavePage()
        {
            StackPanel stack = new StackPanel();

            stack.Children.Add(CreateSectionCard(L.T("存档功能 (含原 F5 快捷存档)"), new UIElement[] {
                CreateCommandButton(L.T("💾 随时免费快速存档 (不消耗救世干酒)"), "cheat_save", true),
                CreateTwoColRow(
                    CreateCommandButton(L.T("开启菜单免酒随时存档"), "wh_sys_NoSavePotion = 1", false),
                    CreateCommandButton(L.T("恢复原版存档限制"), "wh_sys_NoSavePotion = 0", false)
                )
            }));

            stack.Children.Add(CreateSectionCard(L.T("偷窃、洗白与魅力"), new UIElement[] {
                CreateConfirmedCommandButton(L.T("🏷 洗白背包全部赃物 (⚠已穿赃物会卸下)"), "cheat_own_stolen_items",
                    L.T("注意：洗白赃物会重建带红手印的物品。\n如果你身上或红/绿/黄套装里正穿着刚偷/扒来的【赃物】，它们会被卸下并移出套装（合法装备不受影响）。\n\n建议：扒完装备先洗白，再穿到身上存套装！\n确定现在洗白背包里的赃物吗？"), true),
                CreateCommandButton(L.T("✨ 一键魅力拉满 (原地洗澡+魅力增益，不脱衣)"), "cheat_charm", false),
                CreateTwoColRow(
                    CreateCommandButton(L.T("🔓 跳过撬锁 (免开锁器)"), "cheat_no_lockpicking nolockpicks:true", false),
                    CreateCommandButton(L.T("🖐 跳过扒窃小游戏"), "cheat_no_pickpocketing", false)
                )
            }));

            stack.Children.Add(CreateSectionCard(L.T("地图、传送、马匹与视角"), new UIElement[] {
                CreateTwoColRow(
                    CreateCommandButton(L.T("🗺 点亮全地图迷雾"), "cheat_reveal_map", false),
                    CreateCommandButton(L.T("🚩 传送到地图红旗标记点"), "cheat_teleport_to_checkpoint", false)
                ),
                CreateTwoColRow(
                    CreateCommandButton(L.T("🐎 当前骑乘马占为己有"), "cheat_horse_own", false),
                    CreateCommandButton(L.T("🐎 召唤马匹到身边"), "cheat_horse_teleport", false)
                ),
                CreateTwoColRow(
                    CreateCommandButton(L.T("🧼 一键洗干净马匹"), "cheat_horse_wash", false),
                    CreateCommandButton(L.T("👻 切换穿墙模式"), "cheat_no_clip", false)
                ),
                CreateTwoColRow(
                    CameraButton(true),
                    CameraButton(false)
                ),
                OrbitToggleButton()
            }));

            return stack;
        }

        private UIElement BuildItemsStatsPage()
        {
            StackPanel stack = new StackPanel();

            TextBox moneyBox = CreateInputBox("5000", 90);
            Button addMoneyBtn = CreateActionButton(L.T("添加格罗申"), true);
            addMoneyBtn.Click += delegate
            {
                int val;
                if (int.TryParse(moneyBox.Text.Trim(), out val) && val > 0)
                    SendCommand("cheat_add_money amount:" + val);
                else
                    SetStatus(L.T("请输入正整数金额"), true);
            };
            Grid moneyRow = new Grid();
            moneyRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            moneyRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            Grid.SetColumn(moneyBox, 0);
            Grid.SetColumn(addMoneyBtn, 1);
            moneyBox.Margin = new Thickness(0, 0, 6, 0);
            moneyRow.Children.Add(moneyBox);
            moneyRow.Children.Add(addMoneyBtn);

            stack.Children.Add(CreateSectionCard(L.T("金钱、负重与经验倍率"), new UIElement[] {
                moneyRow,
                CreateThreeColRow(
                    CreateCommandButton(L.T("+1000 钱"), "cheat_add_money amount:1000", false),
                    CreateCommandButton(L.T("+5000 钱"), "cheat_add_money amount:5000", false),
                    CreateCommandButton(L.T("+50000 钱"), "cheat_add_money amount:50000", false)
                ),
                CreateTwoColRow(
                    CreateCommandButton(L.T("🎒 负重 +100磅/力量"), "cheat_add_buff_carry_weight amount:100", false),
                    CreateCommandButton(L.T("恢复正常负重"), "cheat_add_buff_carry_weight amount:0", false)
                ),
                CreateThreeColRow(
                    CreateCommandButton(L.T("经验 +200%"), "cheat_add_buff_xp amount:200", false),
                    CreateCommandButton(L.T("经验 +500%"), "cheat_add_buff_xp amount:500", false),
                    CreateCommandButton(L.T("恢复经验 1×"), "cheat_add_buff_xp amount:0", false)
                )
            }));

            stack.Children.Add(CreateSectionCard(L.T("常用神药与补给一键刷取"), new UIElement[] {
                CreateTwoColRow(
                    CreateCommandButton(L.T("🧪 金盏花回血药 ×5"), "cheat_add_item exact:b38c34b7-6016-4f64-9ba2-65e1ce31d4a1 amount:5", false),
                    CreateCommandButton(L.T("💊 消化药剂(解毒) ×5"), "cheat_add_item exact:2f566495-fbee-4b58-9abb-6a5287b2e681 amount:5", false)
                ),
                CreateTwoColRow(
                    CreateCommandButton(L.T("🍷 救世干酒 ×5"), "cheat_add_item exact:d273bcad-6b58-4eae-9d2a-800c40176cfd amount:5", false),
                    CreateCommandButton(L.T("😴 亨利催眠药剂 ×5"), "cheat_add_item exact:c4755706-216b-447e-ba4e-a7e51a7c04d1 amount:5", false)
                ),
                CreateTwoColRow(
                    CreateCommandButton(L.T("☠ 亨利祸根剧毒 ×5"), "cheat_add_item exact:de4fa13c-def3-4b1f-b4f9-eb8a21f0adb3 amount:5", false),
                    CreateCommandButton(L.T("🔑 开锁器 ×20"), "cheat_add_item exact:8d76f58e-a521-4205-a7e8-9ac077eee5f0 amount:20", false)
                ),
                CreateTwoColRow(
                    CreateCommandButton(L.T("🩹 绷带 ×10"), "cheat_add_item exact:9fa3000e-3807-48a8-bed8-81427f0bda55 amount:10", false),
                    CreateCommandButton(L.T("🍯 蜂蜜 ×10"), "cheat_add_item exact:7beb4bdc-6478-455c-8746-afb92c604be8 amount:10", false)
                )
            }));

            TextBox itemNameBox = CreateInputBox(L.T("输入物品名或英文ID"), 170);
            TextBox itemCountBox = CreateInputBox("1", 46);
            Button addItemBtn = CreateActionButton(L.T("刷取"), false);
            addItemBtn.Click += delegate
            {
                string name = itemNameBox.Text.Trim();
                int amt = 1;
                int.TryParse(itemCountBox.Text.Trim(), out amt);
                if (amt <= 0) amt = 1;
                if (string.IsNullOrEmpty(name))
                {
                    SetStatus(L.T("请输入物品名称关键词"), true);
                    return;
                }
                SendCommand("cheat_add_item any:" + name + " amount:" + amt);
            };
            Grid itemSearchRow = new Grid();
            itemSearchRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            itemSearchRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            itemSearchRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            itemNameBox.Margin = new Thickness(0, 0, 6, 0);
            itemCountBox.Margin = new Thickness(0, 0, 6, 0);
            Grid.SetColumn(itemNameBox, 0);
            Grid.SetColumn(itemCountBox, 1);
            Grid.SetColumn(addItemBtn, 2);
            itemSearchRow.Children.Add(itemNameBox);
            itemSearchRow.Children.Add(itemCountBox);
            itemSearchRow.Children.Add(addItemBtn);

            ComboBox statCombo = CreateComboBox(new string[] {
                L.T("strength | 力量"),
                L.T("agility | 敏捷"),
                L.T("vitality | 活力"),
                L.T("speech | 口才")
            });
            TextBox statLvlBox = CreateInputBox("20", 46);
            Button setStatBtn = CreateActionButton(L.T("设属性"), false);
            setStatBtn.Click += delegate
            {
                string key = ((string)statCombo.SelectedItem).Split('|')[0].Trim();
                int lvl;
                if (int.TryParse(statLvlBox.Text.Trim(), out lvl) && lvl >= 1 && lvl <= 30)
                    SendCommand("cheat_set_stat_level stat:" + key + " level:" + lvl);
                else
                    SetStatus(L.T("属性等级范围 1~30"), true);
            };
            Grid statRow = new Grid { Margin = new Thickness(0, 6, 0, 0) };
            statRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            statRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            statRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            statCombo.Margin = new Thickness(0, 0, 6, 0);
            statLvlBox.Margin = new Thickness(0, 0, 6, 0);
            Grid.SetColumn(statCombo, 0);
            Grid.SetColumn(statLvlBox, 1);
            Grid.SetColumn(setStatBtn, 2);
            statRow.Children.Add(statCombo);
            statRow.Children.Add(statLvlBox);
            statRow.Children.Add(setStatBtn);

            ComboBox skillCombo = CreateComboBox(new string[] {
                L.T("lockpicking | 撬锁"),
                L.T("thievery | 偷窃"),
                L.T("stealth | 潜行"),
                L.T("fencing | 作战"),
                L.T("weapon_sword | 刀剑"),
                L.T("heavy_weapons | 重武器"),
                L.T("marksmanship | 射击"),
                L.T("craftsmanship | 工艺(打铁)"),
                L.T("alchemy | 炼金"),
                L.T("horse_riding | 骑术"),
                L.T("houndmaster | 驯犬"),
                L.T("survival | 生存")
            });
            TextBox skillLvlBox = CreateInputBox("20", 46);
            Button setSkillBtn = CreateActionButton(L.T("设技能"), false);
            setSkillBtn.Click += delegate
            {
                string key = ((string)skillCombo.SelectedItem).Split('|')[0].Trim();
                int lvl;
                if (int.TryParse(skillLvlBox.Text.Trim(), out lvl) && lvl >= 1 && lvl <= 30)
                    SendCommand("cheat_set_skill_level exact:" + key + " level:" + lvl);
                else
                    SetStatus(L.T("技能等级范围 1~30"), true);
            };
            Grid skillRow = new Grid { Margin = new Thickness(0, 6, 0, 0) };
            skillRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            skillRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            skillRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            skillCombo.Margin = new Thickness(0, 0, 6, 0);
            skillLvlBox.Margin = new Thickness(0, 0, 6, 0);
            Grid.SetColumn(skillCombo, 0);
            Grid.SetColumn(skillLvlBox, 1);
            Grid.SetColumn(setSkillBtn, 2);
            skillRow.Children.Add(skillCombo);
            skillRow.Children.Add(skillLvlBox);
            skillRow.Children.Add(setSkillBtn);

            stack.Children.Add(CreateSectionCard(L.T("搜索刷物品 & 属性技能设定"), new UIElement[] {
                itemSearchRow,
                CreateHint(L.T("注意: 玩家基础属性和技能调高后无法降低 (最高 30 级)")),
                statRow,
                skillRow
            }));

            return stack;
        }

        private UIElement BuildWorldTimePage()
        {
            StackPanel stack = new StackPanel();

            stack.Children.Add(CreateSectionCard(L.T("游戏时间控制"), new UIElement[] {
                CreateThreeColRow(
                    CreateCommandButton(L.T("⏩ 快进 1 小时"), "cheat_set_time hours:1", false),
                    CreateCommandButton(L.T("⏩ 快进 6 小时"), "cheat_set_time hours:6", false),
                    CreateCommandButton(L.T("⏩ 快进 12 小时"), "cheat_set_time hours:12", false)
                ),
                CreateHint(L.T("时间流速 (游戏默认 15:1，即现实1分钟=游戏15分钟)")),
                CreateTwoColRow(
                    CreateCommandButton(L.T("默认流速 (15:1)"), "cheat_set_time_speed ratio:15", false),
                    CreateCommandButton(L.T("同步现实 (1:1)"), "cheat_set_time_speed ratio:1", false)
                ),
                CreateTwoColRow(
                    CreateCommandButton(L.T("极速流逝 (120:1)"), "cheat_set_time_speed ratio:120", false),
                    CreateCommandButton(L.T("⏸ 冻结昼夜时间 (0)"), "cheat_set_time_speed ratio:0", false)
                )
            }));

            stack.Children.Add(CreateSectionCard(L.T("天气即时切换"), new UIElement[] {
                CreateTwoColRow(
                    CreateCommandButton(L.T("☀ 晴朗无云"), "cheat_set_weather id:1", false),
                    CreateCommandButton(L.T("⛅ 少云晴天"), "cheat_set_weather id:3", false)
                ),
                CreateTwoColRow(
                    CreateCommandButton(L.T("☁ 阴天无雨"), "cheat_set_weather id:5", false),
                    CreateCommandButton(L.T("🌧 阵雨天气"), "cheat_set_weather id:8", false)
                ),
                CreateTwoColRow(
                    CreateCommandButton(L.T("🌫 浓雾细雨"), "cheat_set_weather id:11", false),
                    CreateCommandButton(L.T("⛈ 暴风雨"), "cheat_set_weather id:13", false)
                )
            }));

            TextBox customCmdBox = CreateInputBox(L.T("例如: cheat_find_items any:sword"), 220);
            Button runCustomBtn = CreateActionButton(L.T("执行"), true);
            runCustomBtn.Click += delegate
            {
                string cmd = customCmdBox.Text.Trim();
                if (!string.IsNullOrEmpty(cmd))
                    SendCommand(cmd);
            };
            Grid customRow = new Grid();
            customRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            customRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            customCmdBox.Margin = new Thickness(0, 0, 6, 0);
            Grid.SetColumn(customCmdBox, 0);
            Grid.SetColumn(runCustomBtn, 1);
            customRow.Children.Add(customCmdBox);
            customRow.Children.Add(runCustomBtn);

            stack.Children.Add(CreateSectionCard(L.T("自定义控制台指令 (兜底)"), new UIElement[] {
                customRow
            }));

            return stack;
        }

        private UIElement BuildFunPage()
        {
            StackPanel stack = new StackPanel();

            // 0. Slaughter Superman Mode
            stack.Children.Add(CreateSectionCard(L.T("屠城超人模式"), new UIElement[] {
                CreateHint(L.T("开启后：所有攻击挥空/被格挡照样前方一击致命 + 物理击飞，攻击与挨打零体力消耗")),
                CreateTwoColRow(
                    CreateCommandButton(L.T("🔥 开启屠城超人"), "cheat_superman_on", true),
                    CreateCommandButton(L.T("🔄 恢复正常战斗"), "cheat_superman_off", false)
                )
            }));

            // 0.5 Sword Qi Wave Mode
            _swordQiIndicatorBadge = new Border();
            _swordQiIndicatorBadge.Background = BrushOf(System.Windows.Media.Color.FromRgb(26, 22, 18));
            _swordQiIndicatorBadge.BorderBrush = BrushOf(System.Windows.Media.Color.FromRgb(82, 68, 44));
            _swordQiIndicatorBadge.BorderThickness = new Thickness(1);
            _swordQiIndicatorBadge.CornerRadius = new CornerRadius(4);
            _swordQiIndicatorBadge.Padding = new Thickness(8, 4, 8, 4);

            _swordQiIndicatorText = new TextBlock();
            _swordQiIndicatorText.Text = L.T("○ 剑气状态：未开启");
            _swordQiIndicatorText.FontFamily = new System.Windows.Media.FontFamily(L.UiFont);
            _swordQiIndicatorText.FontSize = 11;
            _swordQiIndicatorText.Foreground = BrushOf(TextMuted);
            _swordQiIndicatorBadge.Child = _swordQiIndicatorText;

            Button swordQiOnBtn = CreateActionButton(L.T("⚔ 开启挥剑剑气 (远程斩杀)"), true);
            swordQiOnBtn.ToolTip = "cheat_swordqi_on";
            swordQiOnBtn.Click += delegate
            {
                SendCommands(new string[] { "cheat_swordqi_on" }, L.T("已开启挥剑剑气"), delegate
                {
                    SetSwordQiIndicator(true);
                });
            };

            Button swordQiOffBtn = CreateActionButton(L.T("关闭剑气"), false);
            swordQiOffBtn.ToolTip = "cheat_swordqi_off";
            swordQiOffBtn.Click += delegate
            {
                SendCommands(new string[] { "cheat_swordqi_off" }, L.T("已关闭挥剑剑气"), delegate
                {
                    SetSwordQiIndicator(false);
                });
            };

            stack.Children.Add(CreateSectionCard(L.T("剑气纵横 (挥剑射出炽烈剑气，命中即死)"), new UIElement[] {
                CreateHint(L.T("挥剑/攻击时朝准星方向射出一道约 27 米的月牙火花剑气，贯穿路径上所有目标，命中即死并溅血击退")),
                _swordQiIndicatorBadge,
                CreateTwoColRow(swordQiOnBtn, swordQiOffBtn)
            }));

            // 0.6 Lightning Slash Mode
            _lightningIndicatorBadge = new Border();
            _lightningIndicatorBadge.Background = BrushOf(System.Windows.Media.Color.FromRgb(26, 22, 18));
            _lightningIndicatorBadge.BorderBrush = BrushOf(System.Windows.Media.Color.FromRgb(82, 68, 44));
            _lightningIndicatorBadge.BorderThickness = new Thickness(1);
            _lightningIndicatorBadge.CornerRadius = new CornerRadius(4);
            _lightningIndicatorBadge.Padding = new Thickness(8, 4, 8, 4);

            _lightningIndicatorText = new TextBlock();
            _lightningIndicatorText.Text = L.T("○ 雷电斩状态：未开启");
            _lightningIndicatorText.FontFamily = new System.Windows.Media.FontFamily(L.UiFont);
            _lightningIndicatorText.FontSize = 11;
            _lightningIndicatorText.Foreground = BrushOf(TextMuted);
            _lightningIndicatorBadge.Child = _lightningIndicatorText;

            Button lightningOnBtn = CreateActionButton(L.T("⚡ 开启雷电斩 (三态雷剑气+天雷处决)"), true);
            lightningOnBtn.ToolTip = "cheat_lightning_on";
            lightningOnBtn.Click += delegate
            {
                SendCommands(new string[] { "cheat_lightning_on" }, L.T("已开启雷电斩"), delegate
                {
                    SetLightningIndicator(true);
                });
            };

            Button lightningOffBtn = CreateActionButton(L.T("关闭雷电斩"), false);
            lightningOffBtn.ToolTip = "cheat_lightning_off";
            lightningOffBtn.Click += delegate
            {
                SendCommands(new string[] { "cheat_lightning_off" }, L.T("已关闭雷电斩"), delegate
                {
                    SetLightningIndicator(false);
                });
            };

            stack.Children.Add(CreateSectionCard(L.T("雷霆万钧 · 雷电斩 (完挥后三态雷剑气 + 1血禁锢 + 天雷处决)"), new UIElement[] {
                CreateHint(L.T("完成挥刀后随机挥出左斜月牙 / 右斜月牙 / 十字×字雷电剑气，命中先扣至1血并禁锢定身，随后天雷降临处决！")),
                _lightningIndicatorBadge,
                CreateTwoColRow(lightningOnBtn, lightningOffBtn)
            }));

            // 0.7 God's Redemption Mode
            _redemptionIndicatorBadge = new Border();
            _redemptionIndicatorBadge.Background = BrushOf(System.Windows.Media.Color.FromRgb(26, 22, 18));
            _redemptionIndicatorBadge.BorderBrush = BrushOf(System.Windows.Media.Color.FromRgb(82, 68, 44));
            _redemptionIndicatorBadge.BorderThickness = new Thickness(1);
            _redemptionIndicatorBadge.CornerRadius = new CornerRadius(4);
            _redemptionIndicatorBadge.Padding = new Thickness(8, 4, 8, 4);

            _redemptionIndicatorText = new TextBlock();
            _redemptionIndicatorText.Text = L.T("○ 上帝救赎状态：未开启");
            _redemptionIndicatorText.FontFamily = new System.Windows.Media.FontFamily(L.UiFont);
            _redemptionIndicatorText.FontSize = 11;
            _redemptionIndicatorText.Foreground = BrushOf(TextMuted);
            _redemptionIndicatorBadge.Child = _redemptionIndicatorText;

            Button redemptionOnBtn = CreateActionButton(L.T("✝ 开启上帝救赎 (圣光收尸+护主秒杀)"), true);
            redemptionOnBtn.ToolTip = "cheat_redemption_on";
            redemptionOnBtn.Click += delegate
            {
                SendCommands(new string[] { "cheat_redemption_on" }, L.T("已开启上帝救赎"), delegate
                {
                    SetRedemptionIndicator(true);
                });
            };

            Button redemptionOffBtn = CreateActionButton(L.T("关闭上帝救赎"), false);
            redemptionOffBtn.ToolTip = "cheat_redemption_off";
            redemptionOffBtn.Click += delegate
            {
                SendCommands(new string[] { "cheat_redemption_off" }, L.T("已关闭上帝救赎"), delegate
                {
                    SetRedemptionIndicator(false);
                });
            };

            stack.Children.Add(CreateSectionCard(L.T("✝ 上帝救赎 (死后10秒圣光升天清理 + 长按Q审判圣光)"), new UIElement[] {
                CreateHint(L.T("1) 敌人/动物死后10秒圣光超度并永久剥落战利品；2) 长按 Q 召唤审判上帝发射圣光（不独占Q键，E键正常交互），击中敌人空中张开腿脚翻滚3圈落地！")),
                _redemptionIndicatorBadge,
                CreateTwoColRow(redemptionOnBtn, redemptionOffBtn)
            }));

            // 0.75 Filming / Dramatic Performance Tools
            stack.Children.Add(CreateSectionCard(L.T("🎬 短视频拍摄演出 (鬼畜转圈 · 固定机位 · 摆拍)"), new UIElement[] {
                CreateHint(L.T("开启后仅旋转亨利模型与上帝圣光（360° 同步大风车），W/A/S/D 移动与鼠标转向 100% 正常操控，不晕镜头！可边跑边转，按 End 还可锁定自由环绕机位。")),
                CreateTwoColRow(
                    CreateCommandButton(L.T("🌀 开启鬼畜转圈 (1.35圈/秒)"), "cheat_spin_on", true),
                    CreateCommandButton(L.T("⏹ 停止转圈"), "cheat_spin_off", false)
                ),
                CreateTwoColRow(
                    OrbitToggleButton(),
                    CreateCommandButton(L.T("⚔ 一键刷 10 强盗摆拍"), "cheat_a2_test10", false)
                )
            }));

            // 0.8 Brotherhood / Skirmish Simulator
            Button spawnAlliesBtn = CreateActionButton(L.T("🛡 召唤 3 名满甲友军骑士"), true);
            spawnAlliesBtn.ToolTip = "cheat_spawn_allies";
            spawnAlliesBtn.Click += delegate
            {
                SendCommands(new string[] { "cheat_spawn_allies" }, L.T("已召唤 3 名友军骑士助战"));
            };

            Button spawnBanditsBtn = CreateActionButton(L.T("⚔ 刷出 5 名敌对强盗"), false);
            spawnBanditsBtn.ToolTip = "cheat_spawn_bandits";
            spawnBanditsBtn.Click += delegate
            {
                SendCommands(new string[] { "cheat_spawn_bandits" }, L.T("已在前方刷出 5 名敌对强盗"));
            };

            Button clearSummonedBtn = CreateActionButton(L.T("🧹 清理所有召唤的 NPC"), false);
            clearSummonedBtn.ToolTip = "cheat_clear_summoned";
            clearSummonedBtn.Click += delegate
            {
                SendCommands(new string[] { "cheat_clear_summoned" }, L.T("已清理召唤的 NPC"));
            };

            stack.Children.Add(CreateSectionCard(L.T("👥 召唤“兄弟连” / 大混战模拟器"), new UIElement[] {
                CreateHint(L.T("随时在身边召唤友军骑士助战，或在前方刷出强盗开启中世纪大混战！")),
                CreateTwoColRow(spawnAlliesBtn, spawnBanditsBtn),
                clearSummonedBtn
            }));

            // 1. Portable Storage & QoL Magic
            stack.Children.Add(CreateSectionCard(L.T("随身黑科技 & 懒人神器"), new UIElement[] {
                CreateTwoColRow(
                    CreateCommandButton(L.T("📦 原地打开私人储物箱"), "cheat_stash", true),
                    CreateCommandButton(L.T("🐴 原地打开马鞍袋背包"), "cheat_horse_inventory", false)
                ),
                CreateTwoColRow(
                    CreateCommandButton(L.T("🍎 食物永不变质保鲜"), "cheat_add_buff exact:cheat_item_decay_off", false),
                    CreateCommandButton(L.T("恢复食物腐烂"), "cheat_remove_buff exact:cheat_item_decay_off", false)
                ),
                CreateTwoColRow(
                    CreateCommandButton(L.T("😇 好声望 10× / 坏声望归 0"), "cheat_add_buff exact:cheat_reputation_4", false),
                    CreateCommandButton(L.T("恢复正常声望"), "cheat_remove_buff exact:cheat_reputation_4", false)
                )
            }));

            // 2. Superpowers & Speed & Horse Boost
            stack.Children.Add(CreateSectionCard(L.T("超能力变身 & 极速神行"), new UIElement[] {
                CreateThreeColRow(
                    CreateCommandButton(L.T("⚡ 2× 神行"), "cheat_add_buff exact:cheat_speed_2", false),
                    CreateCommandButton(L.T("⚡ 4× 飞奔"), "cheat_add_buff exact:cheat_speed_4", false),
                    CreateCommandButton(L.T("⚡ 10× 闪电侠"), "cheat_add_buff exact:cheat_speed_10", false)
                ),
                CreateCommandButton(L.T("恢复正常移动速度"), "cheat_remove_buff any:cheat_speed_", false),
                CreateTwoColRow(
                    CreateCommandButton(L.T("🦸 临时全能超人 (全能力100)"), "cheat_add_buff exact:cheat_hero", true),
                    CreateCommandButton(L.T("取消全能超人"), "cheat_remove_buff exact:cheat_hero", false)
                ),
                CreateTwoColRow(
                    CreateCommandButton(L.T("💨 原力前冲模式开关"), "cheat_phys_push", false),
                    CreateCommandButton(L.T("🐎 神马暴走 (先瞄准马匹)"), "cheat_add_buff exact:cheat_horse", false)
                )
            }));

            // 3. Potion Buffs without Drinking
            stack.Children.Add(CreateSectionCard(L.T("免喝药直享神药 Buff"), new UIElement[] {
                CreateTwoColRow(
                    CreateCommandButton(L.T("🦉 夜枭夜视 (黑夜变白昼)"), "cheat_add_potion_buff id:05", false),
                    CreateCommandButton(L.T("🎭 吟游诗人 (口才暴涨)"), "cheat_add_potion_buff id:06", false)
                ),
                CreateThreeColRow(
                    CreateCommandButton(L.T("🐾 猫步潜行"), "cheat_add_potion_buff id:04", false),
                    CreateCommandButton(L.T("🐺 伊索防兽"), "cheat_add_potion_buff id:07", false),
                    CreateCommandButton(L.T("🍺 瞬间醒酒"), "cheat_add_potion_buff id:10", false)
                )
            }));

            // 4. Spawn & NPC Teleport & Cinematic
            TextBox npcBox = CreateInputBox(L.T("输入 NPC 英文名 (如 bara)"), 170);
            Button pullNpcBtn = CreateActionButton(L.T("拉到身边"), false);
            pullNpcBtn.Click += delegate
            {
                string n = npcBox.Text.Trim();
                if (string.IsNullOrEmpty(n)) { SetStatus(L.T("请输入 NPC 名称"), true); return; }
                SendCommand("cheat_teleport_npc_to_player any:" + n);
            };
            Button tpNpcBtn = CreateActionButton(L.T("瞬移过去"), false);
            tpNpcBtn.Click += delegate
            {
                string n = npcBox.Text.Trim();
                if (string.IsNullOrEmpty(n)) { SetStatus(L.T("请输入 NPC 名称"), true); return; }
                SendCommand("cheat_teleport_to_npc any:" + n);
            };
            Grid npcRow = new Grid();
            npcRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            npcRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            npcRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            npcBox.Margin = new Thickness(0, 0, 6, 0);
            pullNpcBtn.Margin = new Thickness(0, 0, 5, 0);
            Grid.SetColumn(npcBox, 0);
            Grid.SetColumn(pullNpcBtn, 1);
            Grid.SetColumn(tpNpcBtn, 2);
            npcRow.Children.Add(npcBox);
            npcRow.Children.Add(pullNpcBtn);
            npcRow.Children.Add(tpNpcBtn);

            stack.Children.Add(CreateSectionCard(L.T("生物召唤、NPC 传送 & 奇幻滤镜"), new UIElement[] {
                CreateHint(L.T("原地召唤动物/生物 (练箭、整活、刷肉用):")),
                CreateThreeColRow(
                    CreateCommandButton(L.T("🐺 刷野狼"), "cheat_spawn id:17", false),
                    CreateCommandButton(L.T("🐗 刷野猪"), "cheat_spawn id:1", false),
                    CreateCommandButton(L.T("🦌 刷雄鹿"), "cheat_spawn id:11", false)
                ),
                CreateThreeColRow(
                    CreateCommandButton(L.T("🐄 刷奶牛"), "cheat_spawn id:4", false),
                    CreateCommandButton(L.T("🐑 刷绵羊"), "cheat_spawn id:13", false),
                    CreateCommandButton(L.T("🐎 刷匹马"), "cheat_spawn id:6", false)
                ),
                npcRow,
                CreateTwoColRow(
                    CreateCommandButton(L.T("🎬 隐藏 HUD (纯享截图)"), "cheat_set_hud enable:false", false),
                    CreateCommandButton(L.T("📺 恢复 HUD 显示"), "cheat_set_hud enable:true", false)
                ),
                CreateThreeColRow(
                    CreateCommandButton(L.T("🌙 梦幻月夜"), "cheat_set_weather id:18", false),
                    CreateCommandButton(L.T("✨ 迷幻梦境"), "cheat_set_weather id:16", false),
                    CreateCommandButton(L.T("🔥 末日火海"), "cheat_set_weather id:24", false)
                )
            }));

            return stack;
        }

        private Border CreateSectionCard(string title, UIElement[] items)
        {
            Border card = new Border();
            card.Background = BrushOf(BgCard);
            card.BorderBrush = BrushOf(System.Windows.Media.Color.FromRgb(74, 58, 36));
            card.BorderThickness = new Thickness(1);
            card.CornerRadius = new CornerRadius(5);
            card.Padding = new Thickness(10, 8, 10, 10);
            card.Margin = new Thickness(0, 0, 0, 8);

            StackPanel sp = new StackPanel();
            TextBlock hdr = new TextBlock();
            hdr.Text = "◆  " + title;
            hdr.FontFamily = new System.Windows.Media.FontFamily(L.UiFont);
            hdr.FontSize = 12;
            hdr.FontWeight = FontWeights.Bold;
            hdr.Foreground = BrushOf(GoldBright);
            hdr.Margin = new Thickness(0, 0, 0, 6);
            sp.Children.Add(hdr);

            for (int i = 0; i < items.Length; i++)
            {
                FrameworkElement fe = items[i] as FrameworkElement;
                if (fe != null && i > 0)
                {
                    fe.Margin = new Thickness(fe.Margin.Left, fe.Margin.Top + 5, fe.Margin.Right, fe.Margin.Bottom);
                }
                sp.Children.Add(items[i]);
            }

            card.Child = sp;
            return card;
        }

        private TextBlock CreateHint(string text)
        {
            TextBlock tb = new TextBlock();
            tb.Text = text;
            tb.FontFamily = new System.Windows.Media.FontFamily(L.UiFont);
            tb.FontSize = 10.5;
            tb.Foreground = BrushOf(TextMuted);
            tb.TextWrapping = TextWrapping.Wrap;
            return tb;
        }

        private Grid CreateTwoColRow(UIElement left, UIElement right)
        {
            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(6) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Grid.SetColumn(left, 0);
            Grid.SetColumn(right, 2);
            g.Children.Add(left);
            g.Children.Add(right);
            return g;
        }

        private Grid CreateThreeColRow(UIElement a, UIElement b, UIElement c)
        {
            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(5) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(5) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Grid.SetColumn(a, 0);
            Grid.SetColumn(b, 2);
            Grid.SetColumn(c, 4);
            g.Children.Add(a);
            g.Children.Add(b);
            g.Children.Add(c);
            return g;
        }

        private Button CreateCommandButton(string label, string command, bool highlight)
        {
            Button btn = CreateActionButton(label, highlight);
            btn.ToolTip = command;
            btn.Click += delegate { SendCommand(command); };
            return btn;
        }

        private Button CreateMultiCommandButton(string label, string[] commands, bool highlight, string tooltip)
        {
            Button btn = CreateActionButton(label, highlight);
            btn.ToolTip = tooltip;
            btn.Click += delegate { SendCommands(commands, label); };
            return btn;
        }

        private Button CreateConfirmedCommandButton(string label, string command, string confirmMessage, bool highlight)
        {
            Button btn = CreateActionButton(label, highlight);
            btn.ToolTip = command;
            btn.Click += delegate
            {
                MessageBoxResult res = MessageBox.Show(this, confirmMessage, L.T("操作确认"), MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (res == MessageBoxResult.Yes)
                {
                    SendCommand(command);
                }
            };
            return btn;
        }

        private Button CreateActionButton(string label, bool highlight)
        {
            Button btn = new Button();
            btn.Content = label;
            btn.FontFamily = new System.Windows.Media.FontFamily(L.UiFont);
            btn.FontSize = 11.2;
            btn.Padding = new Thickness(7, 7, 7, 7);
            btn.Cursor = Cursors.Hand;

            System.Windows.Media.Color normalBg = highlight
                ? System.Windows.Media.Color.FromRgb(88, 66, 32)
                : BgBtn;
            System.Windows.Media.Color borderCol = highlight
                ? GoldBright
                : System.Windows.Media.Color.FromRgb(105, 82, 42);

            btn.Foreground = BrushOf(TextMain);
            btn.Background = BrushOf(normalBg);
            btn.BorderBrush = BrushOf(borderCol);
            btn.BorderThickness = new Thickness(1);

            ControlTemplate tpl = new ControlTemplate(typeof(Button));
            FrameworkElementFactory borderFactory = new FrameworkElementFactory(typeof(Border));
            borderFactory.Name = "bd";
            borderFactory.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Button.BackgroundProperty));
            borderFactory.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(Button.BorderBrushProperty));
            borderFactory.SetValue(Border.BorderThicknessProperty, new TemplateBindingExtension(Button.BorderThicknessProperty));
            borderFactory.SetValue(Border.CornerRadiusProperty, new CornerRadius(4));
            borderFactory.SetValue(Border.PaddingProperty, new TemplateBindingExtension(Button.PaddingProperty));

            FrameworkElementFactory cpFactory = new FrameworkElementFactory(typeof(ContentPresenter));
            cpFactory.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            cpFactory.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            borderFactory.AppendChild(cpFactory);
            tpl.VisualTree = borderFactory;
            btn.Template = tpl;

            btn.MouseEnter += delegate { btn.Background = BrushOf(BgBtnHover); };
            btn.MouseLeave += delegate { btn.Background = BrushOf(normalBg); };
            return btn;
        }

        private Button CreateHeaderIconButton(string text, string tooltip)
        {
            Button btn = CreateActionButton(text, false);
            btn.Width = 28;
            btn.Height = 26;
            btn.Padding = new Thickness(0);
            btn.ToolTip = tooltip;
            return btn;
        }

        private Button CreateTabButton(string title, int index)
        {
            Button btn = CreateActionButton(title, false);
            btn.Margin = new Thickness(2, 0, 2, 0);
            btn.Padding = new Thickness(2, 6, 2, 6);
            btn.FontSize = 11.2;
            btn.FontWeight = FontWeights.SemiBold;
            btn.Click += delegate { SwitchTab(index); };
            return btn;
        }

        private void SwitchTab(int index)
        {
            for (int i = 0; i < _tabPages.Count; i++)
            {
                _tabPages[i].Visibility = (i == index) ? Visibility.Visible : Visibility.Collapsed;
                Button tb = _tabButtons[i];
                if (i == index)
                {
                    tb.Background = BrushOf(System.Windows.Media.Color.FromRgb(96, 72, 34));
                    tb.BorderBrush = BrushOf(GoldBright);
                    tb.Foreground = BrushOf(GoldBright);
                }
                else
                {
                    tb.Background = BrushOf(BgBtn);
                    tb.BorderBrush = BrushOf(System.Windows.Media.Color.FromRgb(82, 65, 36));
                    tb.Foreground = BrushOf(TextMuted);
                }
            }
        }

        private TextBox CreateInputBox(string defaultText, double width)
        {
            TextBox tb = new TextBox();
            tb.Text = defaultText;
            tb.MinWidth = width;
            tb.FontFamily = new System.Windows.Media.FontFamily(L.UiFont);
            tb.FontSize = 12;
            tb.Padding = new Thickness(7, 5, 7, 5);
            tb.Background = BrushOf(BgInput);
            tb.Foreground = BrushOf(TextMain);
            tb.CaretBrush = BrushOf(GoldBright);
            tb.BorderBrush = BrushOf(GoldBorder);
            tb.BorderThickness = new Thickness(1);
            tb.VerticalContentAlignment = VerticalAlignment.Center;
            return tb;
        }

        private ComboBox CreateComboBox(string[] items)
        {
            ComboBox cb = new ComboBox();
            cb.FontFamily = new System.Windows.Media.FontFamily(L.UiFont);
            cb.FontSize = 11.5;
            cb.Padding = new Thickness(6, 5, 6, 5);
            foreach (string item in items) cb.Items.Add(item);
            cb.SelectedIndex = 0;
            return cb;
        }

        private void SetStatus(string message, bool isError)
        {
            _execStatusText.Text = message;
            _execStatusText.Foreground = BrushOf(isError ? AccentRed : AccentGreen);
        }

        private Process GetGameProcess()
        {
            Process[] procs = Process.GetProcessesByName("KingdomCome");
            for (int i = 0; i < procs.Length; i++)
            {
                if (procs[i].MainWindowHandle != IntPtr.Zero) return procs[i];
            }
            return null;
        }

        private void SetUnbreakableIndicator(bool enabled)
        {
            if (_unbreakableIndicatorText == null || _unbreakableIndicatorBadge == null) return;
            if (enabled)
            {
                _unbreakableIndicatorText.Text = L.T("● 当前状态：已开启（武器 / 盾牌 / 护甲 / 鞋子 0 损耗）");
                _unbreakableIndicatorText.Foreground = BrushOf(AccentGreen);
                _unbreakableIndicatorBadge.BorderBrush = BrushOf(AccentGreen);
                _unbreakableIndicatorBadge.Background = BrushOf(System.Windows.Media.Color.FromRgb(22, 38, 24));
            }
            else
            {
                _unbreakableIndicatorText.Text = L.T("○ 当前状态：未开启（武器/护甲按原版掉耐久，鞋子已全局免磨）");
                _unbreakableIndicatorText.Foreground = BrushOf(TextMuted);
                _unbreakableIndicatorBadge.BorderBrush = BrushOf(System.Windows.Media.Color.FromRgb(82, 68, 44));
                _unbreakableIndicatorBadge.Background = BrushOf(System.Windows.Media.Color.FromRgb(26, 22, 18));
            }
        }

        private void SetSwordQiIndicator(bool enabled)
        {
            if (_swordQiIndicatorText == null || _swordQiIndicatorBadge == null) return;
            if (enabled)
            {
                _swordQiIndicatorText.Text = L.T("● 剑气状态：已开启（挥剑射出 27 米穿透剑气，命中即死）");
                _swordQiIndicatorText.Foreground = BrushOf(AccentGreen);
                _swordQiIndicatorBadge.BorderBrush = BrushOf(AccentGreen);
                _swordQiIndicatorBadge.Background = BrushOf(System.Windows.Media.Color.FromRgb(22, 38, 24));
            }
            else
            {
                _swordQiIndicatorText.Text = L.T("○ 剑气状态：未开启");
                _swordQiIndicatorText.Foreground = BrushOf(TextMuted);
                _swordQiIndicatorBadge.BorderBrush = BrushOf(System.Windows.Media.Color.FromRgb(82, 68, 44));
                _swordQiIndicatorBadge.Background = BrushOf(System.Windows.Media.Color.FromRgb(26, 22, 18));
            }
        }

        private void SetLightningIndicator(bool enabled)
        {
            if (_lightningIndicatorText == null || _lightningIndicatorBadge == null) return;
            if (enabled)
            {
                _lightningIndicatorText.Text = L.T("● 雷电斩状态：已开启（完挥随机三态雷剑气 + 1血禁锢乌云法阵 + 天雷处决）");
                _lightningIndicatorText.Foreground = BrushOf(AccentGreen);
                _lightningIndicatorBadge.BorderBrush = BrushOf(AccentGreen);
                _lightningIndicatorBadge.Background = BrushOf(System.Windows.Media.Color.FromRgb(22, 38, 24));
            }
            else
            {
                _lightningIndicatorText.Text = L.T("○ 雷电斩状态：未开启");
                _lightningIndicatorText.Foreground = BrushOf(TextMuted);
                _lightningIndicatorBadge.BorderBrush = BrushOf(System.Windows.Media.Color.FromRgb(82, 68, 44));
                _lightningIndicatorBadge.Background = BrushOf(System.Windows.Media.Color.FromRgb(26, 22, 18));
            }
        }

        private void SetRedemptionIndicator(bool enabled)
        {
            if (_redemptionIndicatorText == null || _redemptionIndicatorBadge == null) return;
            if (enabled)
            {
                _redemptionIndicatorText.Text = L.T("● 上帝救赎状态：已开启（10秒圣光收尸升天 + 逆风3轮圣光护主）");
                _redemptionIndicatorText.Foreground = BrushOf(AccentGreen);
                _redemptionIndicatorBadge.BorderBrush = BrushOf(AccentGreen);
                _redemptionIndicatorBadge.Background = BrushOf(System.Windows.Media.Color.FromRgb(22, 38, 24));
            }
            else
            {
                _redemptionIndicatorText.Text = L.T("○ 上帝救赎状态：未开启");
                _redemptionIndicatorText.Foreground = BrushOf(TextMuted);
                _redemptionIndicatorBadge.BorderBrush = BrushOf(System.Windows.Media.Color.FromRgb(82, 68, 44));
                _redemptionIndicatorBadge.Background = BrushOf(System.Windows.Media.Color.FromRgb(26, 22, 18));
            }
        }

        private void SetupCustomSfxWatcher()
        {
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                _sfxDirPath = Path.Combine(baseDir, "sfx");
                _sfxMixer = new LowLatencySfxMixer();
                _sfxMixer.PreloadDirectory(_sfxDirPath);
                _kcdLogPath = Path.GetFullPath(Path.Combine(baseDir, "..", "..", "kcd.log"));
                if (File.Exists(_kcdLogPath))
                {
                    FileInfo fi = new FileInfo(_kcdLogPath);
                    _sfxLogOffset = fi.Length;
                }
                else
                {
                    _sfxLogOffset = 0;
                }

                _sfxWatcherRunning = true;
                _sfxThread = new Thread(delegate()
                {
                    while (_sfxWatcherRunning)
                    {
                        PollCustomSfxLog();
                        Thread.Sleep(12);
                    }
                });
                _sfxThread.IsBackground = true;
                _sfxThread.Name = "KCD2_SFX_Watcher";
                _sfxThread.Start();

                // Redundant F5 edge-detector fallback so F5 NEVER stops working even if Windows drops WH_KEYBOARD_LL
                _f5FallbackThread = new Thread(delegate()
                {
                    bool prevDown = false;
                    while (_sfxWatcherRunning)
                    {
                        try
                        {
                            bool down = (GetAsyncKeyState(0x74) & 0x8000) != 0;
                            if (down && !prevDown)
                            {
                                if (IsGameOrSelfForeground() && (DateTime.UtcNow - _lastF5Toggle).TotalMilliseconds > 280)
                                {
                                    // Give WH_KEYBOARD_LL 45ms to handle first; if it was silently dropped by Windows, fallback triggers & heals hook!
                                    Thread.Sleep(45);
                                    if ((DateTime.UtcNow - _lastF5Toggle).TotalMilliseconds > 280 && IsGameOrSelfForeground())
                                    {
                                        _lastF5Toggle = DateTime.UtcNow;
                                        Dispatcher.BeginInvoke(new Action(delegate()
                                        {
                                            ReinstallKeyboardHook();
                                            if (IsVisible) HideOverlayAndReturnToGame();
                                            else ShowOverlay();
                                        }));
                                    }
                                }
                            }
                            prevDown = down;
                        }
                        catch { }
                        Thread.Sleep(30);
                    }
                });
                _f5FallbackThread.IsBackground = true;
                _f5FallbackThread.Name = "KCD2_F5_Watchdog";
                _f5FallbackThread.Start();
            }
            catch { }
        }

        private void PollCustomSfxLog()
        {
            try
            {
                if (string.IsNullOrEmpty(_kcdLogPath) || !File.Exists(_kcdLogPath)) return;
                using (FileStream fs = new FileStream(_kcdLogPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                {
                    long len = fs.Length;
                    if (_sfxLogOffset < 0 || len < _sfxLogOffset)
                    {
                        _sfxLogOffset = len;
                        return;
                    }
                    if (len == _sfxLogOffset) return;

                    long toRead = len - _sfxLogOffset;
                    if (toRead > 262144L)
                    {
                        _sfxLogOffset = len;
                        return;
                    }

                    fs.Seek(_sfxLogOffset, SeekOrigin.Begin);
                    byte[] bytes = new byte[(int)toRead];
                    int read = fs.Read(bytes, 0, bytes.Length);
                    _sfxLogOffset += read;

                    if (read <= 0) return;
                    string chunk = System.Text.Encoding.UTF8.GetString(bytes, 0, read);
                    bool hasSfx = chunk.IndexOf("[KCD2_SFX]", StringComparison.Ordinal) >= 0;
                    bool hasShake = chunk.IndexOf("[KCD2_SHAKE]", StringComparison.Ordinal) >= 0;
                    if (!hasSfx && !hasShake) return;

                    string[] lines = chunk.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                    for (int i = 0; i < lines.Length; i++)
                    {
                        int idx = lines[i].IndexOf("[KCD2_SFX]", StringComparison.Ordinal);
                        if (idx >= 0)
                        {
                            string key = lines[i].Substring(idx + 10).Trim();
                            PlayCustomSfxKey(key);
                        }
                        int sidx = lines[i].IndexOf("[KCD2_SHAKE]", StringComparison.Ordinal);
                        if (sidx >= 0)
                        {
                            string payload = lines[i].Substring(sidx + 12).Trim();
                            HandleThirdPersonShakePayload(payload);
                        }
                    }
                }
            }
            catch { }
        }

        private static float ParseInvariantFloat(string s, float fallback)
        {
            float v;
            if (float.TryParse(s, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out v) && !float.IsNaN(v) && !float.IsInfinity(v))
                return v;
            return fallback;
        }

        private void PlayCustomSfxKey(string rawKey)
        {
            try
            {
                if (_sfxMixer == null || string.IsNullOrEmpty(rawKey)) return;

                // Optional 3D spatial suffix "@pan,dist" (e.g. HOLY_ASCEND:1@0.35,0.82 or POS:A1@-0.40,0.75)
                float pan = 0.0f;
                float dist = 1.0f;
                int at = rawKey.IndexOf('@');
                if (at >= 0)
                {
                    string sp = rawKey.Substring(at + 1);
                    rawKey = rawKey.Substring(0, at);
                    int comma = sp.IndexOf(',');
                    if (comma >= 0)
                    {
                        pan = ParseInvariantFloat(sp.Substring(0, comma), 0.0f);
                        dist = ParseInvariantFloat(sp.Substring(comma + 1), 1.0f);
                    }
                    else
                    {
                        pan = ParseInvariantFloat(sp, 0.0f);
                    }
                }

                // Live 3D camera-relative spatial update for active A1 / A2 voices
                if (rawKey.StartsWith("POS:", StringComparison.Ordinal))
                {
                    string grp = rawKey.Substring(4);
                    _sfxMixer.UpdateGroupSpatial(grp, pan, dist);
                    return;
                }

                int colon = rawKey.IndexOf(':');
                string key = colon < 0 ? rawKey : rawKey.Substring(0, colon);

                // Priority channel: Lightning Slash (100% independent, never cut off or faded by Holy Redemption)
                if (key == "LIGHTNING_SLASH") { _sfxMixer.Play("lightning_slash.wav", "LIGHTNING", key, 0.85f); return; }
                if (key == "LIGHTNING_HIT") { _sfxMixer.Play("lightning_hit.wav", "LIGHTNING", key, 0.90f); return; }
                if (key == "LIGHTNING_CLOUD") { _sfxMixer.Play("lightning_cloud.wav", "LIGHTNING", key, 0.85f); return; }
                if (key == "LIGHTNING_EXECUTE") { _sfxMixer.Play("lightning_execute.wav", "LIGHTNING", key, 0.96f); return; }

                // Master stop when God's Redemption is turned off
                if (key == "HOLY_OFF")
                {
                    _sfxMixer.FadeGroup("A1", 120f);
                    _sfxMixer.FadeGroup("A2", 120f);
                    _sfxMixer.FadeGroup("A2_IMPACT", 120f);
                    return;
                }

                // A1 Corpse Ascension: seamless 3D spatial crossfades matching approved v9 curve
                if (key == "HOLY_ABORT") { _sfxMixer.FadeGroup("A1", 150f); return; }
                if (key == "HOLY_ASCEND") { _sfxMixer.FadeGroup("A1", 150f); _sfxMixer.PlaySpatial("holy_ascend.wav", "A1", key, 0.82f, pan, dist); return; }
                if (key == "HOLY_DROP") { _sfxMixer.FadeGroup("A1", 200f); _sfxMixer.PlaySpatial("holy_drop.wav", "A1", key, 0.92f, pan, dist); return; }
                if (key == "HOLY_LIFT") { _sfxMixer.FadeGroup("A1", 200f); _sfxMixer.PlaySpatial("holy_lift.wav", "A1", key, 0.86f, pan, dist); return; }
                if (key == "HOLY_RECEIVE") { _sfxMixer.FadeGroup("A1", 220f); _sfxMixer.PlaySpatial("holy_receive.wav", "A1", key, 0.86f, pan, dist); return; }

                // A2 Judgment Beam: seamless 3D spatial handoffs matching approved v10 curve
                if (key == "HOLY_CANCEL") { _sfxMixer.FadeGroup("A2", 120f); return; }
                if (key == "HOLY_RELEASE") { _sfxMixer.FadeGroup("A2", 180f); _sfxMixer.PlaySpatial("holy_release.wav", "A2", key, 0.86f, pan, dist); return; }
                if (key == "HOLY_WRATH") { _sfxMixer.FadeGroup("A2", 120f); _sfxMixer.PlaySpatial("holy_wrath.wav", "A2", key, 0.88f, pan, dist); return; }
                if (key == "HOLY_SEAL") { _sfxMixer.FadeKey("HOLY_WRATH", 220f); _sfxMixer.PlaySpatial("holy_seal.wav", "A2", key, 0.90f, pan, dist); return; }
                if (key == "HOLY_BEAM")
                {
                    _sfxMixer.FadeKey("HOLY_WRATH", 140f);
                    _sfxMixer.FadeKey("HOLY_SEAL", 180f);
                    _sfxMixer.FadeKey("HOLY_BEAM", 160f);
                    _sfxMixer.PlaySpatial("holy_beam.wav", "A2", key, 0.92f, pan, dist);
                    return;
                }
                if (key == "HOLY_WAVE") { _sfxMixer.PlaySpatial("holy_wave.wav", "A2", key, 0.72f, pan, dist); return; }
                if (key == "HOLY_IMPACT") { _sfxMixer.PlaySpatial("holy_impact.wav", "A2_IMPACT", key, 0.92f, pan, dist); return; }
            }
            catch { }
        }

        private volatile bool _statusCheckBusy = false;

        private void UpdateGameStatus()
        {
            if (_statusCheckBusy) return;
            _statusCheckBusy = true;
            ThreadPool.QueueUserWorkItem(delegate
            {
                int foundPid = 0;
                try
                {
                    Process p = GetGameProcess();
                    if (p != null) foundPid = p.Id;
                }
                catch { }
                _cachedGamePid = foundPid;
                Dispatcher.BeginInvoke(new Action(delegate()
                {
                    try
                    {
                        ApplyGameStatusPid(foundPid);
                    }
                    finally
                    {
                        _statusCheckBusy = false;
                    }
                }));
            });
        }

        private void ApplyGameStatusPid(int foundPid)
        {
            if (foundPid != 0)
            {
                if (_lastGamePid != 0 && _lastGamePid != foundPid)
                {
                    SetUnbreakableIndicator(false);
                    SetSwordQiIndicator(false);
                    SetLightningIndicator(false);
                    SetRedemptionIndicator(false);
                }
                _lastGamePid = foundPid;
                _gameStatusText.Text = L.T("● 游戏已连接");
                _gameStatusText.Foreground = BrushOf(AccentGreen);
                _launchGameBtn.Visibility = Visibility.Collapsed;
            }
            else
            {
                if (_lastGamePid != 0)
                {
                    SetUnbreakableIndicator(false);
                    SetSwordQiIndicator(false);
                    SetLightningIndicator(false);
                    SetRedemptionIndicator(false);
                }
                _lastGamePid = 0;
                _gameStatusText.Text = L.T("○ 未检测到游戏");
                _gameStatusText.Foreground = BrushOf(AccentRed);
                _launchGameBtn.Visibility = Visibility.Visible;
            }
        }

        private void SendCommand(string command)
        {
            SendCommands(new string[] { command }, L.T("已执行: ") + command, null);
        }

        private void SendCommands(string[] commands, string statusLabel)
        {
            SendCommands(commands, statusLabel, null);
        }

        private void SendCommands(string[] commands, string statusLabel, Action onSuccess)
        {
            if (_isSendingCommand || commands == null || commands.Length == 0) return;
            Process game = GetGameProcess();
            if (game == null)
            {
                SetStatus(L.T("未检测到 KingdomCome.exe，请先启动游戏！"), true);
                return;
            }

            _isSendingCommand = true;
            IntPtr gameHwnd = game.MainWindowHandle;
            IntPtr myHwnd = new WindowInteropHelper(this).Handle;
            bool keepOpen = (_keepOpenCheck.IsChecked == true);

            Thread worker = new Thread(delegate()
            {
                try
                {
                    FocusWindowForce(gameHwnd);
                    Thread.Sleep(55);

                    IntPtr imeWnd = ImmGetDefaultIMEWnd(gameHwnd);
                    if (imeWnd != IntPtr.Zero)
                    {
                        SendMessage(imeWnd, 0x0283, (IntPtr)0x0006, IntPtr.Zero);
                        Thread.Sleep(25);
                    }

                    SendScanKey(0x29);
                    Thread.Sleep(110);

                    for (int i = 0; i < commands.Length; i++)
                    {
                        SendUnicodeString(commands[i]);
                        Thread.Sleep(40);
                        SendScanKey(0x1C);
                        Thread.Sleep(60);
                    }

                    SendScanKey(0x29);
                    Thread.Sleep(45);

                    Dispatcher.BeginInvoke(new Action(delegate()
                    {
                        if (keepOpen)
                        {
                            if (!IsVisible) Show();
                            FocusWindowForce(myHwnd);
                        }
                        else
                        {
                            Hide();
                        }
                        SetStatus(statusLabel, false);
                        if (onSuccess != null) onSuccess();
                    }));
                }
                catch (Exception ex)
                {
                    Dispatcher.BeginInvoke(new Action(delegate()
                    {
                        SetStatus(L.T("发送失败: ") + ex.Message, true);
                    }));
                }
                finally
                {
                    _isSendingCommand = false;
                }
            });
            worker.IsBackground = true;
            worker.Start();
        }

        public void ShowOverlay()
        {
            CenterWindow();
            Topmost = false;
            Topmost = true;
            if (!IsVisible) Show();
            if (WindowState == WindowState.Minimized) WindowState = WindowState.Normal;
            Activate();
            IntPtr myHwnd = new WindowInteropHelper(this).Handle;
            FocusWindowForce(myHwnd);
            UpdateGameStatus();
        }

        public void HideOverlayAndReturnToGame()
        {
            Hide();
            Process game = GetGameProcess();
            if (game != null)
            {
                FocusWindowForce(game.MainWindowHandle);
            }
        }

        private void MainWindow_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                e.Handled = true;
                HideOverlayAndReturnToGame();
            }
        }

        private void MainWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            _viewTimer.Stop();
            SetCameraState(false);
            _sfxWatcherRunning = false;
            if (_sfxMixer != null) { _sfxMixer.Dispose(); _sfxMixer = null; }
            if (_hookId != IntPtr.Zero)
            {
                UnhookWindowsHookEx(_hookId);
                _hookId = IntPtr.Zero;
            }
            if (_trayIcon != null)
            {
                _trayIcon.Visible = false;
                _trayIcon.Dispose();
            }
        }

        private void SetupTrayIcon()
        {
            _trayIcon = new Forms.NotifyIcon();
            _trayIcon.Text = L.T("天国：拯救2 F5修改器 (按 F5 呼出)");
            _trayIcon.Icon = CreateTrayShieldIcon();
            _trayIcon.Visible = true;

            Forms.ContextMenuStrip menu = new Forms.ContextMenuStrip();
            menu.Items.Add(L.T("显示 / 隐藏面板 (F5)"), null, delegate
            {
                if (IsVisible) HideOverlayAndReturnToGame();
                else ShowOverlay();
            });
            menu.Items.Add(L.T("退出修改器"), null, delegate
            {
                Application.Current.Shutdown();
            });
            _trayIcon.ContextMenuStrip = menu;
            _trayIcon.DoubleClick += delegate { ShowOverlay(); };
        }

        private System.Drawing.Icon CreateTrayShieldIcon()
        {
            Bitmap bmp = new Bitmap(16, 16);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(System.Drawing.Color.FromArgb(28, 22, 16));
                using (System.Drawing.Pen p = new System.Drawing.Pen(System.Drawing.Color.FromArgb(216, 169, 76), 2))
                {
                    g.DrawRectangle(p, 1, 1, 13, 13);
                }
                using (System.Drawing.Brush b = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(216, 169, 76)))
                using (Font f = new Font(L.UiFont, 8, System.Drawing.FontStyle.Bold))
                {
                    g.DrawString("K", f, b, 2, 1);
                }
            }
            return System.Drawing.Icon.FromHandle(bmp.GetHicon());
        }

        private delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);

        private IntPtr _wheelHook;
        private LowLevelKeyboardProc _wheelProc;
        private DispatcherTimer _zoomTimer = new DispatcherTimer();
        private DispatcherTimer _viewTimer = new DispatcherTimer();
        private ushort _zoomKey;
        private long _until;
        private long _logPos;
        private int _cameraPid;
        private string _partial = "";
        private bool _third;
        private readonly string _cameraLog = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
            @"..\..\Bin\Win64MasterMasterSteamPGO\KCD2_TPVCamera.log"));

        private void StartCameraControls()
        {
            IsVisibleChanged += delegate { _overlayVisible = IsVisible; };
            _wheelProc = OnCameraWheel;
            _zoomTimer.Interval = TimeSpan.FromMilliseconds(12);
            _zoomTimer.Tick += delegate {
                if (!CameraForeground() || NowMs() >= _until) StopZoom();
            };
            _viewTimer.Interval = TimeSpan.FromMilliseconds(160);
            _viewTimer.Tick += delegate { ReadCameraState(); };
            _viewTimer.Start();
        }

        private static long NowMs() { return Stopwatch.GetTimestamp() * 1000L / Stopwatch.Frequency; }

        private void ReadCameraState()
        {
            if (_cameraPid != _lastGamePid)
            {
                _cameraPid = _lastGamePid;
                _logPos = 0;
                _partial = "";
                SetCameraState(false);
            }
            if (_cameraPid == 0) return;
            try
            {
                using (FileStream fs = new FileStream(_cameraLog, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                {
                    if (fs.Length < _logPos) { _logPos = 0; _partial = ""; SetCameraState(false); }
                    if (fs.Length == _logPos) return;
                    fs.Position = _logPos;
                    byte[] data = new byte[Math.Min(65536L, fs.Length - _logPos)];
                    int n = fs.Read(data, 0, data.Length);
                    _logPos += n;
                    string[] lines = (_partial + System.Text.Encoding.UTF8.GetString(data,0,n)).Split('\n');
                    _partial = lines[lines.Length-1];
                    for (int i=0; i<lines.Length-1; i++)
                    {
                        if (lines[i].Contains("Third-person camera ENABLED")) SetCameraState(true);
                        if (lines[i].Contains("Third-person camera DISABLED")) SetCameraState(false);
                    }
                }
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        private void SetCameraState(bool third)
        {
            _third = third;
            if (!third)
            {
                _tpvFgAllowed = false;
                StopZoom();
                if (_wheelHook != IntPtr.Zero) UnhookWindowsHookEx(_wheelHook);
                _wheelHook = IntPtr.Zero;
            }
            else if (_wheelHook == IntPtr.Zero)
            {
                _wheelHook = SetWindowsHookEx(14, _wheelProc, GetModuleHandle(null), 0);
                if (_wheelHook == IntPtr.Zero) SetStatus(L.T("第三人称滚轮监听启动失败"), true);
            }
        }

        private bool CameraForeground()
        {
            if (!_third || IsVisible || _isSendingCommand || _cameraPid == 0) return false;
            uint pid;
            GetWindowThreadProcessId(GetForegroundWindow(), out pid);
            return pid == (uint)_cameraPid;
        }

        private static bool CameraKey(ushort key, bool up)
        {
            INPUT[] arr = new INPUT[1];
            arr[0].type = 1;
            arr[0].u.ki.wVk = key;
            arr[0].u.ki.dwFlags = up ? 2u : 0u;
            return SendInput(1, arr, Marshal.SizeOf(typeof(INPUT))) == 1;
        }

        private void StopZoom()
        {
            _zoomTimer.Stop();
            if (_zoomKey != 0) CameraKey(_zoomKey, true);
            _zoomKey = 0;
            _until = 0;
        }

        private IntPtr OnCameraWheel(int code, IntPtr msg, IntPtr data)
        {
            if (code >= 0 && msg == (IntPtr)0x020A && CameraForeground())
            {
                int delta = Marshal.ReadInt32(data, 8) >> 16;
                if (delta != 0)
                {
                    Dispatcher.BeginInvoke(new Action(delegate { ZoomWheel(delta); }));
                }
            }
            return CallNextHookEx(_wheelHook,code,msg,data);
        }

        private void ZoomWheel(int delta)
        {
            if (!CameraForeground()) return;
            ushort key = (ushort)(delta > 0 ? 0x7E : 0x7F); // F15 / F16
            if (_zoomKey != key)
            {
                StopZoom();
                if (!CameraKey(key,false)) return;
                _zoomKey = key;
            }
            long now = NowMs();
            _until = Math.Min(now+340, Math.Max(now,_until)+Math.Max(1,Math.Abs(delta)*95/120));
            _zoomTimer.Start();
        }

        private readonly object _tpvShakeLock = new object();
        private readonly Random _tpvShakeRng = new Random();
        private bool _tpvShakeRunning;
        private long _tpvShakeStartMs;
        private double _tpvShakeDurMs;
        private double _tpvShakeAmpPx;
        private double _tpvShakeFreqHz;
        private double _tpvShakeAngle;
        private double _tpvShakePhase;
        private volatile bool _tpvFgAllowed;
        private volatile bool _overlayVisible;

        private bool IsCameraForegroundThreadSafe()
        {
            if (!_third || _overlayVisible || _isSendingCommand || _cameraPid == 0) return false;
            uint pid;
            GetWindowThreadProcessId(GetForegroundWindow(), out pid);
            return pid == (uint)_cameraPid;
        }

        private static void SendRelativeMouse(int dx, int dy)
        {
            if (dx == 0 && dy == 0) return;
            INPUT[] arr = new INPUT[1];
            arr[0].type = 0; // INPUT_MOUSE
            arr[0].u.mi.dx = dx;
            arr[0].u.mi.dy = dy;
            arr[0].u.mi.dwFlags = 0x0001u; // MOUSEEVENTF_MOVE
            SendInput(1, arr, Marshal.SizeOf(typeof(INPUT)));
        }

        private void HandleThirdPersonShakePayload(string payload)
        {
            if (string.IsNullOrEmpty(payload) || !_third || _overlayVisible) return;
            string[] parts = payload.Split(',');
            float rotAmp = parts.Length > 0 ? ParseInvariantFloat(parts[0], 0.04f) : 0.04f;
            float posAmp = parts.Length > 1 ? ParseInvariantFloat(parts[1], 0.025f) : 0.025f;
            float durSec = parts.Length > 2 ? ParseInvariantFloat(parts[2], 0.20f) : 0.20f;
            TriggerThirdPersonShake(rotAmp, posAmp, durSec);
        }

        private void TriggerThirdPersonShake(float rotAmp, float posAmp, float durSec)
        {
            if (!IsCameraForegroundThreadSafe()) return;
            // Scale rotAmp (0.014..0.10) into crisp, weighty third-person pixel recoil that passes KCD2_TPVCamera smoothing cleanly
            double ampPx = Math.Max(14.0, Math.Min(82.0, rotAmp * 1050.0 + posAmp * 260.0));
            double durMs = Math.Max(120.0, Math.Min(420.0, durSec * 1000.0 + 40.0));
            bool needStart = false;
            lock (_tpvShakeLock)
            {
                long now = NowMs();
                bool overlap = _tpvShakeRunning && (now - _tpvShakeStartMs) < _tpvShakeDurMs;
                if (overlap && ampPx < _tpvShakeAmpPx * 0.65)
                {
                    // Keep stronger active shake (e.g. beam launch) without cutting it short
                    return;
                }
                _tpvShakeStartMs = now;
                _tpvShakeDurMs = durMs;
                _tpvShakeAmpPx = ampPx;
                _tpvShakeFreqHz = 11.5 + _tpvShakeRng.NextDouble() * 3.5;
                // Bias slightly upward/diagonal for cinematic heavy recoil punch
                _tpvShakeAngle = (_tpvShakeRng.NextDouble() * 2.0 - 1.0) * 1.15;
                _tpvShakePhase = _tpvShakeRng.NextDouble() * Math.PI * 2.0;
                _tpvFgAllowed = true;
                if (!_tpvShakeRunning)
                {
                    _tpvShakeRunning = true;
                    needStart = true;
                }
            }
            if (needStart)
            {
                Thread t = new Thread(RunThirdPersonShakeLoop);
                t.IsBackground = true;
                t.Start();
            }
        }

        private void RunThirdPersonShakeLoop()
        {
            int sentX = 0;
            int sentY = 0;
            try
            {
                while (true)
                {
                    long now = NowMs();
                    double u, ampPx, freqHz, ang, ph;
                    lock (_tpvShakeLock)
                    {
                        u = (now - _tpvShakeStartMs) / Math.Max(1.0, _tpvShakeDurMs);
                        ampPx = _tpvShakeAmpPx;
                        freqHz = _tpvShakeFreqHz;
                        ang = _tpvShakeAngle;
                        ph = _tpvShakePhase;
                        if (u >= 1.0 || !_tpvFgAllowed || !IsCameraForegroundThreadSafe())
                        {
                            _tpvShakeRunning = false;
                            break;
                        }
                    }

                    // Crisp initial punch + damped multi-harmonic recoil (passes AimBasisSmoothing=0.3 cleanly!)
                    double env = Math.Exp(-4.4 * u) * (1.0 - u);
                    double primary = Math.Sin(u * freqHz * 0.25 * Math.PI * 2.0 + 0.45);
                    double secondary = 0.42 * Math.Sin(u * freqHz * 0.47 * Math.PI * 2.0 + ph);
                    double kickUp = -0.55 * Math.Sin(Math.PI * Math.Min(1.0, u * 1.65)) * Math.Exp(-2.2 * u);

                    int targetX = (int)Math.Round(ampPx * env * (Math.Sin(ang) * primary + 0.65 * Math.Cos(ang) * secondary));
                    int targetY = (int)Math.Round(ampPx * (kickUp + env * (Math.Cos(ang) * primary * 0.85 - 0.50 * secondary)));

                    int dx = targetX - sentX;
                    int dy = targetY - sentY;
                    if (dx != 0 || dy != 0)
                    {
                        SendRelativeMouse(dx, dy);
                        sentX += dx;
                        sentY += dy;
                    }
                    Thread.Sleep(8);
                }
            }
            catch { }
            finally
            {
                // Guaranteed exact zero-sum return so camera/crosshair NEVER drifts!
                if ((sentX != 0 || sentY != 0) && IsCameraForegroundThreadSafe())
                {
                    SendRelativeMouse(-sentX, -sentY);
                }
                lock (_tpvShakeLock) { _tpvShakeRunning = false; }
            }
        }

        private Button OrbitToggleButton()
        {
            Button b = CreateActionButton(L.T("🎥 自由环绕固定机位 (End)"), false);
            b.ToolTip = L.T("在第三人称下切换 KCD2_TPVCamera 自由环绕模式（快捷键 End）：开启后镜头固定不随亨利旋转，方便拍鬼畜转圈！");
            b.Click += delegate {
                if (_isSendingCommand) return;
                Process game = GetGameProcess();
                if (game == null || game.MainWindowHandle == IntPtr.Zero)
                { SetStatus(L.T("未检测到游戏窗口"), true); return; }
                IntPtr target = game.MainWindowHandle;
                bool keep = _keepOpenCheck.IsChecked == true;
                StopZoom();
                _isSendingCommand = true;
                Hide();
                FocusWindowForce(target);
                ushort key = 0x23; // VK_END (OrbitToggleKey = End in KCD2_TPVCamera.ini)
                Thread worker = new Thread(delegate() {
                    Thread.Sleep(85);
                    bool sent = GetForegroundWindow() == target && CameraKey(key, false);
                    if (sent)
                    {
                        try { Thread.Sleep(110); }
                        finally { CameraKey(key, true); }
                    }
                    Dispatcher.BeginInvoke(new Action(delegate {
                        _isSendingCommand = false;
                        if (keep || !sent) ShowOverlay();
                        SetStatus(sent ? L.T("已切换第三人称自由环绕固定机位 (End)") : L.T("游戏未获得焦点或输入失败，请重试"), !sent);
                    }));
                });
                worker.Start();
            };
            return b;
        }

        private Button CameraButton(bool third)
        {
            Button b = CreateActionButton(third ? L.T("第三人称 · 滚轮调距") : L.T("切回第一人称"), false);
            b.ToolTip = third ? L.T("向上滚动拉近，向下滚动拉远。关闭面板后生效。") : L.T("恢复第一人称，停止滚轮调距");
            b.Click += delegate {
                if (_isSendingCommand) return;
                Process game = GetGameProcess();
                if (game == null || game.MainWindowHandle == IntPtr.Zero)
                { SetStatus(L.T("未检测到游戏窗口"),true); return; }
                IntPtr target = game.MainWindowHandle;
                bool keep = _keepOpenCheck.IsChecked == true;
                StopZoom();
                _isSendingCommand = true;
                Hide();
                FocusWindowForce(target);
                ushort key = (ushort)(third ? 0x7C : 0x7D); // F13 / F14
                Thread worker = new Thread(delegate() {
                    Thread.Sleep(85);
                    bool sent = GetForegroundWindow() == target && CameraKey(key,false);
                    if (sent)
                    {
                        try { Thread.Sleep(145); }
                        finally { CameraKey(key,true); }
                    }
                    Dispatcher.BeginInvoke(new Action(delegate {
                        _isSendingCommand = false;
                        if (keep || !sent) ShowOverlay();
                        SetStatus(sent ? (third ? L.T("已发送第三人称切换请求") : L.T("已发送第一人称切换请求")) : L.T("游戏未获得焦点或输入失败，请重试"), !sent);
                    }));
                });
                worker.Start();
            };
            return b;
        }


        private void ReinstallKeyboardHook()
        {
            try
            {
                if (_hookId != IntPtr.Zero)
                {
                    UnhookWindowsHookEx(_hookId);
                    _hookId = IntPtr.Zero;
                }
                InstallKeyboardHook();
            }
            catch { }
        }

        private void InstallKeyboardHook()
        {
            _hookProc = HookCallback;
            using (Process curProcess = Process.GetCurrentProcess())
            using (ProcessModule curModule = curProcess.MainModule)
            {
                _hookId = SetWindowsHookEx(13, _hookProc, GetModuleHandle(curModule.ModuleName), 0);
            }
        }

        private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0 && (wParam == (IntPtr)0x0100 || wParam == (IntPtr)0x0104))
            {
                int vkCode = Marshal.ReadInt32(lParam);
                if (vkCode == 0x74) // VK_F5
                {
                    int flags = Marshal.ReadInt32(lParam, 8);
                    bool isInjected = (flags & 0x10) != 0;
                    if (!isInjected && (DateTime.UtcNow - _lastF5Toggle).TotalMilliseconds > 220)
                    {
                        if (IsGameOrSelfForeground())
                        {
                            _lastF5Toggle = DateTime.UtcNow;
                            Dispatcher.BeginInvoke(new Action(delegate()
                            {
                                if (IsVisible) HideOverlayAndReturnToGame();
                                else ShowOverlay();
                            }));
                            return (IntPtr)1;
                        }
                    }
                }
            }
            return CallNextHookEx(_hookId, nCode, wParam, lParam);
        }

        private bool IsGameOrSelfForeground()
        {
            IntPtr fg = GetForegroundWindow();
            if (fg == IntPtr.Zero) return false;
            uint pid;
            GetWindowThreadProcessId(fg, out pid);
            if (pid == _selfPid) return true;
            int gpid = _cachedGamePid;
            if (gpid != 0 && pid == (uint)gpid) return true;
            // Fallback only if _cachedGamePid not yet populated (never during steady gameplay)
            if (gpid == 0)
            {
                try
                {
                    Process p = Process.GetProcessById((int)pid);
                    if (p.ProcessName.Equals("KingdomCome", StringComparison.OrdinalIgnoreCase))
                    {
                        _cachedGamePid = (int)pid;
                        return true;
                    }
                }
                catch { }
            }
            return false;
        }

        private static void FocusWindowForce(IntPtr targetHwnd)
        {
            if (targetHwnd == IntPtr.Zero) return;
            IntPtr fg = GetForegroundWindow();
            uint dummyPid;
            uint fgThread = (fg != IntPtr.Zero) ? GetWindowThreadProcessId(fg, out dummyPid) : 0;
            uint curThread = GetCurrentThreadId();
            if (fgThread != 0 && fgThread != curThread)
                AttachThreadInput(curThread, fgThread, true);
            SetForegroundWindow(targetHwnd);
            if (fgThread != 0 && fgThread != curThread)
                AttachThreadInput(curThread, fgThread, false);
        }

        private static void SendScanKey(ushort scanCode)
        {
            INPUT[] inputs = new INPUT[2];
            inputs[0].type = 1;
            inputs[0].u.ki.wScan = scanCode;
            inputs[0].u.ki.dwFlags = 0x0008;

            inputs[1].type = 1;
            inputs[1].u.ki.wScan = scanCode;
            inputs[1].u.ki.dwFlags = 0x0008 | 0x0002;
            SendInput(2, inputs, Marshal.SizeOf(typeof(INPUT)));
        }

        private static void SendUnicodeString(string text)
        {
            if (string.IsNullOrEmpty(text)) return;
            List<INPUT> list = new List<INPUT>();
            for (int i = 0; i < text.Length; i++)
            {
                char ch = text[i];
                INPUT down = new INPUT();
                down.type = 1;
                down.u.ki.wScan = (ushort)ch;
                down.u.ki.dwFlags = 0x0004;
                list.Add(down);

                INPUT up = new INPUT();
                up.type = 1;
                up.u.ki.wScan = (ushort)ch;
                up.u.ki.dwFlags = 0x0004 | 0x0002;
                list.Add(up);
            }
            INPUT[] arr = list.ToArray();
            SendInput((uint)arr.Length, arr, Marshal.SizeOf(typeof(INPUT)));
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct INPUT
        {
            public uint type;
            public InputUnion u;
        }

        [StructLayout(LayoutKind.Explicit)]
        private struct InputUnion
        {
            [FieldOffset(0)] public MOUSEINPUT mi;
            [FieldOffset(0)] public KEYBDINPUT ki;
            [FieldOffset(0)] public HARDWAREINPUT hi;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MOUSEINPUT
        {
            public int dx;
            public int dy;
            public uint mouseData;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct KEYBDINPUT
        {
            public ushort wVk;
            public ushort wScan;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct HARDWAREINPUT
        {
            public uint uMsg;
            public ushort wParamL;
            public ushort wParamH;
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll")]
        private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("kernel32.dll")]
        private static extern uint GetCurrentThreadId();

        [DllImport("user32.dll")]
        private static extern bool AttachThreadInput(uint idAttach, uint idAttachTo, bool fAttach);

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

        [DllImport("imm32.dll")]
        private static extern IntPtr ImmGetDefaultIMEWnd(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int vKey);
    }

    internal sealed class LowLatencySfxMixer : IDisposable
    {
        private const int SampleRate = 44100;
        private const int Channels = 2;
        private const int BufferFrames = 882; // 20ms per buffer
        private const int BufferCount = 4;
        private const int MaxVoices = 32;
        private const int WHDR_DONE = 1;

        [StructLayout(LayoutKind.Sequential)]
        private struct WAVEFORMATEX
        {
            public ushort wFormatTag;
            public ushort nChannels;
            public uint nSamplesPerSec;
            public uint nAvgBytesPerSec;
            public ushort nBlockAlign;
            public ushort wBitsPerSample;
            public ushort cbSize;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct WAVEHDR
        {
            public IntPtr lpData;
            public uint dwBufferLength;
            public uint dwBytesRecorded;
            public IntPtr dwUser;
            public uint dwFlags;
            public uint dwLoops;
            public IntPtr lpNext;
            public IntPtr reserved;
        }

        [DllImport("winmm.dll")]
        private static extern int waveOutOpen(out IntPtr hWaveOut, int uDeviceID, ref WAVEFORMATEX lpFormat, IntPtr dwCallback, IntPtr dwInstance, uint dwFlags);

        [DllImport("winmm.dll")]
        private static extern int waveOutPrepareHeader(IntPtr hWaveOut, IntPtr lpWaveOutHdr, int uSize);

        [DllImport("winmm.dll")]
        private static extern int waveOutUnprepareHeader(IntPtr hWaveOut, IntPtr lpWaveOutHdr, int uSize);

        [DllImport("winmm.dll")]
        private static extern int waveOutWrite(IntPtr hWaveOut, IntPtr lpWaveOutHdr, int uSize);

        [DllImport("winmm.dll")]
        private static extern int waveOutReset(IntPtr hWaveOut);

        [DllImport("winmm.dll")]
        private static extern int waveOutClose(IntPtr hWaveOut);

        private sealed class Voice
        {
            public float[] Data;
            public string Group;
            public string Key;
            public int Pos;
            public float Gain;
            public int FadeTotal;
            public int FadeLeft;
            public bool Spatial;
            public float CurPan;
            public float TargetPan;
            public float CurDist;
            public float TargetDist;
            public float LpL;
            public float LpR;
        }

        private readonly object _lock = new object();
        private readonly Dictionary<string, float[]> _clips = new Dictionary<string, float[]>(StringComparer.OrdinalIgnoreCase);
        private readonly List<Voice> _voices = new List<Voice>();
        private readonly float[] _mixBuf = new float[BufferFrames * Channels];
        private IntPtr _hWaveOut = IntPtr.Zero;
        private volatile bool _running = false;
        private Thread _thread;

        private byte[][] _pcmBuffers;
        private GCHandle[] _pcmPins;
        private IntPtr[] _hdrPtrs;

        public LowLatencySfxMixer()
        {
            try
            {
                WAVEFORMATEX fmt = new WAVEFORMATEX();
                fmt.wFormatTag = 1; // WAVE_FORMAT_PCM
                fmt.nChannels = Channels;
                fmt.nSamplesPerSec = SampleRate;
                fmt.wBitsPerSample = 16;
                fmt.nBlockAlign = (ushort)(Channels * 2);
                fmt.nAvgBytesPerSec = (uint)(SampleRate * fmt.nBlockAlign);
                fmt.cbSize = 0;

                int res = waveOutOpen(out _hWaveOut, -1, ref fmt, IntPtr.Zero, IntPtr.Zero, 0);
                if (res != 0 || _hWaveOut == IntPtr.Zero)
                {
                    _hWaveOut = IntPtr.Zero;
                    return;
                }

                int bytesPerBuf = BufferFrames * Channels * 2;
                int hdrSize = Marshal.SizeOf(typeof(WAVEHDR));
                _pcmBuffers = new byte[BufferCount][];
                _pcmPins = new GCHandle[BufferCount];
                _hdrPtrs = new IntPtr[BufferCount];

                for (int i = 0; i < BufferCount; i++)
                {
                    _pcmBuffers[i] = new byte[bytesPerBuf];
                    _pcmPins[i] = GCHandle.Alloc(_pcmBuffers[i], GCHandleType.Pinned);
                    WAVEHDR hdr = new WAVEHDR();
                    hdr.lpData = _pcmPins[i].AddrOfPinnedObject();
                    hdr.dwBufferLength = (uint)bytesPerBuf;
                    _hdrPtrs[i] = Marshal.AllocHGlobal(hdrSize);
                    Marshal.StructureToPtr(hdr, _hdrPtrs[i], false);
                    waveOutPrepareHeader(_hWaveOut, _hdrPtrs[i], hdrSize);
                    waveOutWrite(_hWaveOut, _hdrPtrs[i], hdrSize);
                }

                _running = true;
                _thread = new Thread(AudioLoop);
                _thread.IsBackground = true;
                _thread.Priority = ThreadPriority.AboveNormal;
                _thread.Start();
            }
            catch
            {
                _hWaveOut = IntPtr.Zero;
                _running = false;
            }
        }

        public void PreloadDirectory(string dir)
        {
            try
            {
                if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return;
                string[] wavs = Directory.GetFiles(dir, "*.wav");
                for (int i = 0; i < wavs.Length; i++)
                {
                    float[] stereo = LoadWavAsStereoFloat(wavs[i]);
                    if (stereo != null && stereo.Length > 0)
                    {
                        lock (_lock) { _clips[Path.GetFileName(wavs[i])] = stereo; }
                    }
                }
            }
            catch { }
        }

        private static float[] LoadWavAsStereoFloat(string path)
        {
            try
            {
                byte[] b = File.ReadAllBytes(path);
                if (b.Length < 44) return null;
                if (b[0] != 'R' || b[1] != 'I' || b[2] != 'F' || b[3] != 'F') return null;

                int channels = 1;
                int bits = 16;
                int dataOffset = -1;
                int dataLen = 0;
                int pos = 12;
                while (pos + 8 <= b.Length)
                {
                    string id = System.Text.Encoding.ASCII.GetString(b, pos, 4);
                    int size = BitConverter.ToInt32(b, pos + 4);
                    pos += 8;
                    if (size < 0 || pos + size > b.Length) break;
                    if (id == "fmt " && size >= 16)
                    {
                        channels = BitConverter.ToInt16(b, pos + 2);
                        bits = BitConverter.ToInt16(b, pos + 14);
                    }
                    else if (id == "data")
                    {
                        dataOffset = pos;
                        dataLen = size;
                        break;
                    }
                    pos += size + (size & 1);
                }
                if (dataOffset < 0 || dataLen <= 0 || bits != 16) return null;

                if (channels == 2)
                {
                    int samples = dataLen / 2;
                    float[] outBuf = new float[samples];
                    for (int i = 0; i < samples; i++)
                    {
                        short v = BitConverter.ToInt16(b, dataOffset + i * 2);
                        outBuf[i] = v * (1.0f / 32768.0f);
                    }
                    return outBuf;
                }
                else
                {
                    int frames = dataLen / 2;
                    float[] outBuf = new float[frames * 2];
                    for (int i = 0; i < frames; i++)
                    {
                        float fv = BitConverter.ToInt16(b, dataOffset + i * 2) * (1.0f / 32768.0f);
                        outBuf[i * 2] = fv;
                        outBuf[i * 2 + 1] = fv;
                    }
                    return outBuf;
                }
            }
            catch { return null; }
        }

        private static float ClampF(float v, float lo, float hi)
        {
            return v < lo ? lo : (v > hi ? hi : v);
        }

        public void Play(string fileName, string group, string key, float gain)
        {
            PlayInternal(fileName, group, key, gain, false, 0.0f, 1.0f);
        }

        public void PlaySpatial(string fileName, string group, string key, float gain, float pan, float dist)
        {
            PlayInternal(fileName, group, key, gain, true, ClampF(pan, -0.85f, 0.85f), ClampF(dist, 0.18f, 1.0f));
        }

        private void PlayInternal(string fileName, string group, string key, float gain, bool spatial, float pan, float dist)
        {
            if (!_running || _hWaveOut == IntPtr.Zero) return;
            lock (_lock)
            {
                float[] clip;
                if (!_clips.TryGetValue(fileName, out clip) || clip == null) return;
                if (_voices.Count >= MaxVoices)
                {
                    int evict = _voices.FindIndex(delegate(Voice x) { return x.Group != "LIGHTNING"; });
                    _voices.RemoveAt(evict >= 0 ? evict : 0);
                }
                Voice v = new Voice();
                v.Data = clip;
                v.Group = group;
                v.Key = key;
                v.Pos = 0;
                v.Gain = gain;
                v.FadeTotal = 0;
                v.FadeLeft = 0;
                v.Spatial = spatial;
                v.CurPan = pan;
                v.TargetPan = pan;
                v.CurDist = dist;
                v.TargetDist = dist;
                v.LpL = 0.0f;
                v.LpR = 0.0f;
                _voices.Add(v);
            }
        }

        public void UpdateGroupSpatial(string group, float pan, float dist)
        {
            float p = ClampF(pan, -0.85f, 0.85f);
            float d = ClampF(dist, 0.18f, 1.0f);
            lock (_lock)
            {
                for (int i = 0; i < _voices.Count; i++)
                {
                    Voice v = _voices[i];
                    if (v.Spatial && v.Group == group)
                    {
                        v.TargetPan = p;
                        v.TargetDist = d;
                    }
                }
            }
        }

        public void FadeGroup(string group, float fadeMs)
        {
            int fadeSamples = Math.Max(64, (int)(fadeMs * SampleRate / 1000.0f));
            lock (_lock)
            {
                for (int i = 0; i < _voices.Count; i++)
                {
                    Voice v = _voices[i];
                    if (v.Group == group && v.FadeTotal == 0)
                    {
                        v.FadeTotal = fadeSamples;
                        v.FadeLeft = fadeSamples;
                    }
                }
            }
        }

        public void FadeKey(string key, float fadeMs)
        {
            int fadeSamples = Math.Max(64, (int)(fadeMs * SampleRate / 1000.0f));
            lock (_lock)
            {
                for (int i = 0; i < _voices.Count; i++)
                {
                    Voice v = _voices[i];
                    if (v.Key == key && v.FadeTotal == 0)
                    {
                        v.FadeTotal = fadeSamples;
                        v.FadeLeft = fadeSamples;
                    }
                }
            }
        }

        private void AudioLoop()
        {
            int hdrSize = Marshal.SizeOf(typeof(WAVEHDR));
            while (_running)
            {
                bool submittedAny = false;
                for (int i = 0; i < BufferCount; i++)
                {
                    if (!_running) break;
                    WAVEHDR hdr = (WAVEHDR)Marshal.PtrToStructure(_hdrPtrs[i], typeof(WAVEHDR));
                    if ((hdr.dwFlags & WHDR_DONE) != 0)
                    {
                        FillBuffer(_pcmBuffers[i]);
                        waveOutWrite(_hWaveOut, _hdrPtrs[i], hdrSize);
                        submittedAny = true;
                    }
                }
                if (!submittedAny) Thread.Sleep(5);
            }
        }

        private void FillBuffer(byte[] pcm)
        {
            Array.Clear(_mixBuf, 0, _mixBuf.Length);
            bool any = false;
            lock (_lock)
            {
                for (int vi = _voices.Count - 1; vi >= 0; vi--)
                {
                    Voice v = _voices[vi];
                    float[] data = v.Data;
                    int pos = v.Pos;
                    float gain = v.Gain;
                    int fadeTotal = v.FadeTotal;
                    int fadeLeft = v.FadeLeft;
                    int framesLeft = (data.Length - pos) / 2;
                    int n = framesLeft < BufferFrames ? framesLeft : BufferFrames;

                    if (n > 0)
                    {
                        any = true;
                        bool spatial = v.Spatial;
                        float curPan = v.CurPan;
                        float tgtPan = v.TargetPan;
                        float curDist = v.CurDist;
                        float tgtDist = v.TargetDist;
                        float lpL = v.LpL;
                        float lpR = v.LpR;

                        for (int f = 0; f < n; f++)
                        {
                            float g = gain;
                            if (fadeTotal > 0)
                            {
                                if (fadeLeft <= 0) { pos = data.Length; break; }
                                float r = (float)fadeLeft / (float)fadeTotal;
                                g *= r * r;
                                fadeLeft--;
                            }
                            int sIdx = pos + f * 2;
                            int mIdx = f * 2;
                            if (!spatial)
                            {
                                _mixBuf[mIdx] += data[sIdx] * g;
                                _mixBuf[mIdx + 1] += data[sIdx + 1] * g;
                            }
                            else
                            {
                                // Smooth per-sample 3D slew (~28ms glide, zero zipper noise when rotating camera)
                                curPan += (tgtPan - curPan) * 0.0008f;
                                curDist += (tgtDist - curDist) * 0.0008f;

                                // Interaural Time Difference (ITD / Haas micro-delay up to 22 samples = 0.50ms)
                                int itd = (int)(Math.Abs(curPan) * 22.0f);
                                int lIdx = sIdx;
                                int rIdx = sIdx + 1;
                                if (curPan > 0.0f)
                                {
                                    int dIdx = sIdx - itd * 2;
                                    if (dIdx >= 0) lIdx = dIdx;
                                }
                                else if (curPan < 0.0f)
                                {
                                    int dIdx = sIdx - itd * 2 + 1;
                                    if (dIdx >= 1) rIdx = dIdx;
                                }
                                float sl = data[lIdx];
                                float sr = data[rIdx];

                                // Distance air-absorption low-pass filter (farther = warmer & softer outdoor acoustics)
                                float lpAlpha = ClampF(0.18f + 0.82f * curDist * curDist, 0.18f, 1.0f);
                                lpL += (sl - lpL) * lpAlpha;
                                lpR += (sr - lpR) * lpAlpha;

                                // Natural stereo-preserving 3D pan + distance attenuation
                                float lGain = (float)Math.Sqrt(0.5 * (1.0 - curPan * 0.78)) * 1.4142f;
                                float rGain = (float)Math.Sqrt(0.5 * (1.0 + curPan * 0.78)) * 1.4142f;
                                float dg = g * curDist;
                                _mixBuf[mIdx] += lpL * lGain * dg;
                                _mixBuf[mIdx + 1] += lpR * rGain * dg;
                            }
                        }
                        if (pos < data.Length) pos += n * 2;
                        v.CurPan = curPan;
                        v.CurDist = curDist;
                        v.LpL = lpL;
                        v.LpR = lpR;
                    }

                    v.Pos = pos;
                    v.FadeLeft = fadeLeft;
                    if (pos >= data.Length || (fadeTotal > 0 && fadeLeft <= 0))
                    {
                        _voices.RemoveAt(vi);
                    }
                }
            }

            if (!any)
            {
                Array.Clear(pcm, 0, pcm.Length);
                return;
            }

            for (int i = 0; i < _mixBuf.Length; i++)
            {
                float x = _mixBuf[i];
                if (x > 0.92f) x = 0.92f + 0.08f * (float)Math.Tanh((x - 0.92f) / 0.08f);
                else if (x < -0.92f) x = -0.92f + 0.08f * (float)Math.Tanh((x + 0.92f) / 0.08f);
                int s = (int)Math.Round(x * 32767.0f);
                if (s > 32767) s = 32767;
                else if (s < -32768) s = -32768;
                pcm[i * 2] = (byte)(s & 0xFF);
                pcm[i * 2 + 1] = (byte)((s >> 8) & 0xFF);
            }
        }

        public void Dispose()
        {
            _running = false;
            try { if (_thread != null && _thread.IsAlive) _thread.Join(250); } catch { }
            if (_hWaveOut != IntPtr.Zero)
            {
                try { waveOutReset(_hWaveOut); } catch { }
                int hdrSize = Marshal.SizeOf(typeof(WAVEHDR));
                for (int i = 0; i < BufferCount; i++)
                {
                    try
                    {
                        if (_hdrPtrs != null && _hdrPtrs[i] != IntPtr.Zero)
                        {
                            waveOutUnprepareHeader(_hWaveOut, _hdrPtrs[i], hdrSize);
                            Marshal.FreeHGlobal(_hdrPtrs[i]);
                            _hdrPtrs[i] = IntPtr.Zero;
                        }
                    }
                    catch { }
                    try
                    {
                        if (_pcmPins != null && _pcmPins[i].IsAllocated) _pcmPins[i].Free();
                    }
                    catch { }
                }
                try { waveOutClose(_hWaveOut); } catch { }
                _hWaveOut = IntPtr.Zero;
            }
        }
    }
}