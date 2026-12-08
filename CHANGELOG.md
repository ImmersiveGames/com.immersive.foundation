# Changelog

All notable changes to this package are documented in this file.

## [0.3.1] - 2026-12-08

- Gives the Unity timer host the design-facing Inspector title and Add Component entry `Foundation Timer Updater`, while preserving its C# type and timer behavior.
- Adds an Editor regression that checks the title of an attached Unity timer host.

## [0.3.0] - 2026-11-25

- Added engine-independent Countdown, Stopwatch, and Frequency timers with explicit scheduler ownership.
- Added the optional Unity timer host for scaled and unscaled frame updates.
- Added NUnit Editor and Play Mode timer contract tests.
- Validated package import and NUnit Editor/Play Mode tests with Unity 6000.6.10f1.

## [0.2.3] - 2026-10-09

- Standardized capability discovery and consumer usage documentation.
- No public API or runtime behavior changes.

## [0.2.2] - 2026-09-24

- Added signed Unity UPM release distribution through GitHub Releases and OpenUPM.
- Preserved all runtime behavior and public APIs.

## [0.2.1] - 2026-09-24

- Added the public MIT license and OpenUPM distribution metadata.
- Preserved all runtime behavior and public APIs from 0.2.0.
