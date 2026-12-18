# Changelog

Notable changes to Bukhumwe, newest first. The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

---

## 2.2.0 - 2026-12-18

Moves Bukhumwe to Unity 6000.7.0f1 and Salo v0.4.0.

### Changed
- Upgraded from Unity 6000.6.7f1 to 6000.7.0f1, and from Salo v0.3.0 to v0.4.0. The Salo package is pinned to its `v0.4.0` tag. Unity 6000.7 brings Addressables 4.2.0, which Salo v0.4.0 needs.
- Saved all assets in Unity 6000.7's format.

### Fixed
- Unity 6000.7 warned on every compile that the Addressables ComponentReference sample's `ComponentReference<T>` lacks `[Serializable]`. The imported sample now has it.

---

## 2.1.0 - 2026-12-09

Moves Bukhumwe to Unity 6000.6.7f1 and Salo v0.3.0, and fixes the bugs found along the way.

### Changed
- Upgraded from Unity 6000.1.0f1 to 6000.6.7f1, and from Salo v0.1.3 to v0.3.0. The Salo package is pinned to its `v0.3.0` tag.
- Saved all assets in Unity 6000.6's format.
- Added an `Android-Release` build profile.
- Reworked `SceneFader`. It starts covered, so the first scene no longer waits on a fade over an empty screen. It fades at a constant speed in unscaled time, without DOTween.
- The scene loaders load their prefabs with Salo's `LoadComponentAsync<T>()`.
- Event handlers and debug buttons run their async work through UniTask instead of `async void`.
- Awaitable methods end in `Async`.
- Moved Salo's setup files from `Assets/Salo/` to `Assets/App/Salo/`.
- Enemy deaths are timed by the explosion animation instead of a fixed delay.
- The title scene's enemy hit sound plays through `SfxPlayer`.
- `AppFlowConfigSO` derives from `ConfigSOBase`, and `RunState`'s values are numbered.
- UI texts no longer receive raycasts.
- Brought the README up to date, and added the font's attribution.

### Fixed
- A prefab that failed to load hung the scene load. Now it fails the scene load.
- The pools' warm-up didn't share Salo's loading budget.
- Waits carried on after their object was destroyed or returned to its pool.
- Tweens carried on after their object was destroyed.
- Player death could start twice when two enemies hit the base at once.
- Reused enemies' flames pointed the way they first flew.
- The killing hit sometimes played no hit sound.
- Full pools left empty objects in the scene.
- The enemy spawner could miss run state changes made while it was disabled.
- The run state was reset during the gameplay scene's teardown.
- URP's default volume profile was missing from the repository.
- Misspelled names, such as `RunEvents.OnScoreUpdated` and `RunConfigSO.StartingPlayerHealth`.

---

## 2.0.0 - 2025-06-27

The first release in this repository, built on Salo v0.1.3 with Unity 6000.1.0f1, for Android.
