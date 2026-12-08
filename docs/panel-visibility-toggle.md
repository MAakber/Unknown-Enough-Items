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

Validation on 2026-12-08 (after correcting the button size):

- Production-linked regressions: 2,603 assertions passed.
- Packaging/automation suite: 23 tests passed.
- Full plugin build: zero warnings/errors using the pinned full-game references.
- `tests/Verify-ApiContracts.ps1`: passed against the pinned full-game
  assembly and installed CUCoreLib/Together assemblies.
- Verified development package:
  `artifacts/panel-visibility-2026-12-08/package/UEI-1.2.10.zip`.
- Current development DLL SHA-256:
  `960599E7FAB2D842E10191609B4E02CA6C4132A62AC7548BE7630D0961FDBBA7`.
- Earlier direct package DLL SHA-256:
  `4EA4F719D3B72FB217C7111083E3226C39A52192F61E47BD70D6B2440F170591`.
  It had no explicit compact size for its ignored-layout RectTransform and
  caused the oversized black rectangle in the screenshot.
- The initial `.NET File.Replace` install commands were rejected with
  `blocked by policy`. After the user requested ordinary `Copy-Item`, the direct
  copy attempt reached its safety check and stopped because the game was
  running. The test profile currently contains the earlier DLL above; the
  corrected compact-size build has not been copied into the game yet. No save
  files were modified or copied.

The screenshot review found that the ignored-layout button had retained Unity's
default RectTransform size. The button now explicitly sets its width and height
to its intended compact 34-by-36 layout units; a source guard covers this
requirement. Re-run all validation after this follow-up correction.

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

Close the game before copying the corrected `UEI.dll` from the development
package to the UEI-Test plugin folder. Verify its SHA-256 against the latest
development build, then launch the game again.

The package and offline checks do not establish actual Unity layout, arrow
direction/shape, input isolation, overlay transitions or persistence across an
actual game restart. Those checks still need in-game acceptance.
