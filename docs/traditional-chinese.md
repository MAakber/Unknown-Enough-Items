# Traditional Chinese UI

UEI now has separate English, Simplified Chinese and Traditional Chinese UI
tables in `src/UeiI18n.cs`. The language setting cycles through `auto`, `zh`,
`zh-Hant` and `en`, displaying the Chinese choices as `简体中文` and `繁體中文`
in every language. The existing `zh` setting continues to select Simplified
Chinese. Manual selection is saved through the existing BepInEx setting.

`zh-Hant`, `zh-TW`, `zh-HK`, `zh-MO` and their underscore variants select the
Traditional UI. Script tags also accept a following region, with an explicit
Hans/Hant script taking precedence over that region. Chinese display names,
Unity-style language names and the existing Chinese/English aliases are
recognized by the same parser used for the settings label and cycle.

Automatic mode checks the live game locale first. If it is empty, it checks
the saved `locale` preference. An unrecognized locale falls back to the Unity
system language, keeping `ChineseTraditional` separate from
`ChineseSimplified` and generic `Chinese`.

Item, liquid, entity, recipe and description text still comes from the existing
game/mod locale lookups. Selecting the Traditional UI does not convert original
text, strip rich text or change the game's language. Custom entries retain the
existing fallback behavior. No conversion library, new Harmony hook or network
request is needed.

The catalog tracks the resolved UI language so cached category labels and search
text refresh even if only the UEI language changes. Equivalent aliases reuse the
catalog. The panel refreshes its placeholder and persistent button tooltips when
the resolved language changes; settings and detail cards use the same tables.

## Automated validation

`tests/I18nTests.cs` links the production i18n helper and checks all three key
sets, nonempty values, format arguments, unknown/missing-key fallbacks, aliases,
the settings cycle, game/preference/system precedence, category/quality labels
and unchanged native text. `WorldSpawningTests.cs` additionally checks the real
catalog's category/search invalidation and alias cache reuse.

Run the linked production regressions with:

```powershell
dotnet run --project tests/UEI.RegressionTests.csproj -c Release -- "$PWD"
```

Build using the repository's pinned full-game reference bundle and the existing
`scripts/ci.py build` command, writing output under `artifacts/`. Keep development
builds separate from an active game installation until runtime testing.

Validation on 2026-12-08 (first local development build; before the following
manual panel visibility update):

- Production-linked regressions: 2,570 assertions passed (baseline: 1,676).
- Packaging/automation suite: 23 tests passed.
- Full plugin build: zero warnings/errors, using the ten real game references
  whose hashes match `.github/build-references/manifest.json`.
- `tests/Verify-ApiContracts.ps1`: passed against that build, the pinned full-game
  assembly and installed CUCoreLib/Together assemblies.
- Development DLL and verified ZIP:
  `artifacts/traditional-chinese-2026-12-08/package/`. The package uses the current
  project version, `1.2.10`, and includes the implementation described above.
- User acceptance feedback: the installed mod worked in Gale's `UEI-Test`
  profile. Individual results for the checklist below were not recorded
  separately.

## In-game acceptance checklist

1. Open the UEI gear and cycle Auto → 简体中文 → 繁體中文 → English → Auto.
   Confirm the choice is retained after restarting the game.
2. In Traditional mode, inspect category labels, search placeholder, crafting
   and acquisition headings, empty states, settings, generic ingredient
   tooltips and placement/cheat messages. Check that glyphs such as 體、醫、藥、
   纖、製、獲 render with the game's existing font and that long text fits or scrolls.
3. Switch the game's language with UEI in Auto and reopen the inventory. Confirm
   the UI follows the game and that search/category caches and persistent gear,
   revive and close-button tooltips do not retain the previous UI language.
4. Keep an English or Simplified game locale and select the Traditional UEI UI.
   Confirm names/descriptions retain the original game/mod text and rich text,
   while UEI controls use Traditional Chinese.

The offline doubles and compilation do not establish actual font coverage,
Unity layout/input behavior or runtime persistence. The user reported successful
in-game testing on 2026-12-08; no automated runtime capture or individual
font/layout/restart-persistence result was recorded.
