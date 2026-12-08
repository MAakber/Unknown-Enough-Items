<!-- version: 1.2.10 -->

## 中文

### 新增与改进

- 新增面板侧边箭头按钮，可手动收起或展开 UEI；按钮样式沿用现有分页按键，显示状态会保存，按 Tab 重开物品栏时沿用上次选择。
- 界面新增繁體中文，可在设置中选择，自动模式也能识别繁体游戏或系统语言。物品和实体的名称、描述继续跟随游戏翻译。
- 现在可以查询物品和液体的已知来源，包括箱子掉落、商人出售和容器中的液体。来源用图标卡片展示，相同来源的重复卡片会合并，特殊条件放在「描述补充」中。
- 新增「实体」分类，可以搜索、收藏商人、生物和场景物件，并查看说明。
- 开启作弊后，点击实体并移动鼠标选择位置，再点一次左键生成；右键或 Esc 取消。有可用贴图的实体会显示半透明预览。
- 作弊模式下可以领取液体。液体会装进临时瓶，默认装满 1 升，瓶子在 5 分钟后消失；背包放不下时会留在脚边。
- 每页卡片行数可以在设置中调整，支持 1 到 4 行，默认 2 行。
- 修复操作面板时误触攻击、拾取等动作的问题。鼠标悬停时仍可移动，输入搜索文字时会屏蔽游戏按键；同时减少列表和搜索的重复刷新。
- 修复部分实体有贴图却显示缺图的问题。没有可用图标时，显示黑紫色方格。

## English

### Changes

- Added a side arrow button matching the existing page controls to hide or show UEI. The saved choice is restored whenever you reopen the inventory with Tab.
- Added a Traditional Chinese UI option and automatic detection for Traditional Chinese game/system languages. Item and entity names and descriptions continue to use the game's translations.
- Look up known item and liquid sources, including crate drops, traders and filled containers. Sources appear as icon cards. Identical source cards are grouped together, and special conditions appear in Notes.
- Browse, search and favorite merchants, creatures and world objects in the new Entities category, and read their descriptions.
- With cheats enabled, select an entity, move the mouse to choose a position, then click again to spawn it. Right-click or Esc cancels. Entities with usable sprites show a translucent preview.
- Receive liquids in a full temporary bottle, normally 1 litre. The bottle expires after 5 minutes. If your inventory is full, it stays nearby.
- Choose 1 to 4 card rows per page in settings. The default is 2.
- Fixed panel interactions accidentally triggering attacks, pickups and other game actions. You can still move while hovering the panel; typing in search blocks game controls. The list and search also avoid repeated refreshes.
- Fixed some entity icons appearing missing despite having a usable sprite. Entries without an icon show a black and purple checkerboard.


Close the game before updating and keep one copy of UEI. Import `UEI-1.2.10.zip` into Gale, or install BepInEx 5 and place `UEI.dll` in `BepInEx/plugins/UEI/`.
