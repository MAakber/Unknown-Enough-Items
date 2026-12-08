# Manual panel visibility toggle

## Behavior

The arrow uses the same black fill, pale pixel border, text style and button
colors as UEI's existing page controls. It attaches to the screen edge at the
same vertical position as the panel's category row. Its side follows the
existing left/right panel setting. It points toward the panel when the panel is
hidden and away from it when the panel is visible.

Clicking the arrow manually saves the visibility preference in the existing
BepInEx config. Pressing Tab still opens and closes the original game inventory.
When the inventory is closed, UEI and its arrow both disappear. When it is
reopened, UEI follows the last saved manual choice. If the panel is hidden,
only the arrow remains available while the inventory is open.

Opening medical, crafting, trade or console overlays still hides the complete
UEI panel, including the toggle. The inventory visibility preference stays
unchanged across these overlays. Entity placement continues to hide UEI and
retain its existing cancel/confirm behavior.

The arrow uses UEI's current interface-language selection. Its tooltip says
"Hide UEI panel" or "Show UEI panel". Clicking it consumes the mouse gesture so
the game does not receive an attack, item pickup, drag or inventory action.

## Implementation contract

`UeiPanelVisibility` owns the small visibility decision and is initialized from
`General/PanelVisible` at plugin startup. Manual changes use the existing
`UeiPlugin.SetPanelVisible` persistence path. `UeiRuntime.TickSafe` evaluates
the native game-overlay/inventory conditions before the saved UEI preference,
then maintains the arrow without running catalogue, recipe or search refreshes
while the panel is hidden. `UeiPanel` parents the arrow beside the list,
refreshes its direction and translated tooltip, and includes its bounds in the
existing mouse-capture boundary.

`PanelVisibilityTests.cs` covers saved visible/hidden defaults, manual changes,
inventory close/reopen, and the show tooltip in all three UI languages. This
production-linked helper does not simulate Unity canvas transforms, clicks,
animation, UI raycasts or live game input.

## Validation and acceptance

Validation on 2026-12-08:

- Production-linked regressions: 2,602 assertions passed.
- Packaging/automation suite: 23 tests passed.
- Full plugin build: zero warnings/errors using the pinned full-game references.
- `tests/Verify-ApiContracts.ps1`: passed against the pinned full-game
  assembly and installed CUCoreLib/Together assemblies.
- Verified development package:
  `artifacts/panel-visibility-2026-12-08/package/UEI-1.2.10.zip`.
- Development DLL SHA-256: `4EA4F719D3B72FB217C7111083E3226C39A52192F61E47BD70D6B2440F170591`.
- Automatic approval review rejected replacing the UEI DLL in Gale's `UEI-Test`
  profile, with the response `blocked by policy`. The installation operation
  stopped; the existing profile DLL remains unchanged at SHA-256
  `E49D7201EA190827E81C742B7F6E651362AB8D1267A19775BAA928FC7DDA8F09`. No game
  process was running, and no save files were modified or copied.

In game, check the following in the `UEI-Test` profile:

1. Open the inventory with Tab. The `<` arrow button sits beside the category
   row and clicking it slides the panel away while leaving the `>` button.
2. Click `>` to restore the panel immediately. Confirm the button matches the
   existing page controls and stays on the outside edge when the panel position
   is switched to the right side.
3. Hide the panel, close and reopen the native inventory with Tab. Confirm only
   the arrow reappears. Show the panel again, close/reopen with Tab, and confirm
   the panel reappears.
4. Close and restart the game after changing the preference. Confirm the
   selected state persists in the BepInEx configuration.
5. Test English, Simplified and Traditional arrow direction and tooltips; hover,
   hold, enter and leave the arrow while checking that it does not attack, pick
   up, drag, or use inventory items.
6. Open crafting, trading and medical overlays and begin/cancel entity
   placement. Confirm the complete UEI control stays hidden and the saved manual
   preference is retained when the normal inventory returns.

The package and offline checks do not establish actual Unity layout, arrow
direction/shape, input isolation, overlay transitions or persistence across an
actual game restart. Those checks still need in-game acceptance.
