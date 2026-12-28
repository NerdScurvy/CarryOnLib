# Changelog

All notable changes to **CarryOnLib** are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project aims to follow [Semantic Versioning](https://semver.org/).

## [1.0.0] - 2026-12-28

Stable release of the 1.0 public API. Requires Vintage Story **1.22.0** or newer
and ships alongside [Carry On](https://mods.vintagestory.at/carryon) 2.0.0.
There are no public API changes since 1.0.0-rc.2; mods built against the
`1.0.0-pre.*` releases must still migrate (see the breaking changes and
migration steps in the [README](README.md)). Vintage Story 1.23 pre-releases have
preliminary compatibility support through Carry On 2.0.0; use them with caution
while 1.23 is still in pre-release.

### Added

- New mod icon.

### Internal

- The `tests/CarryOnLib.Tests` xUnit suite added in 1.0.0-rc.2 (not shipped with
  the mod) covers attribute-tree condition evaluation, asset resolution, carry
  error helper, JSON helpers, model transform parsing, tree serialization, and
  wildcard matching.

## [1.0.0-rc.2] - 2026-12-20

### Fixed

- Normalized dot-notation condition operators in `EvaluateDotNotationLogic` (`CarryOn.Utility.AttributeTreeExtensions`): `&&`/`||` are accepted as `&`/`|`, and empty/whitespace segments (for example from repeated or leading/trailing operators) are ignored instead of being evaluated as missing keys and logged as warnings. Existing precedence and missing/non-boolean key behavior are preserved.
- Hardened inventory/string-array reads: `InventoryConverter` now skips null itemstacks when building backpack slots, and `TreeSerializer` reads string arrays null-safely (treating a missing/null value as empty) to avoid null-reference failures on malformed or partial data.

### Added

- Lightweight xUnit unit test project (`tests/CarryOnLib.Tests`) with coverage for dot-notation condition evaluation, including malformed operator cases.
