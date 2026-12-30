# Changelog

## [4.1.0] - 2026-12-30

- iOS now installs through Swift Package Manager. The CocoaPods dependency on `TapMindALAdapter` is removed.
- Update the iOS adapter from 2.1.13 to 3.0.5 (TapMind iOS SDK 3.1.1).
- **Breaking (iOS):** the adapter class is now `TapMindApplovinAdapter`. It was `TapMindMediationAdapterApplovin`. Update
  the iOS adapter class name of the TapMind custom network in the AppLovin MAX dashboard.
- **Breaking (iOS):** iOS builds now need all of these:
  - Target minimum iOS version 15.0 or higher in Player Settings.
  - Unity 2021.3 or higher.
  - AppLovin MAX Unity plugin 8.6.6 or higher.
  - External Dependency Manager with Swift Package Manager turned on: `com.google.external-dependency-manager` 1.2.189 or
    higher, or `com.unity.external-dependency-manager` 2.1.0 or higher.
- Add the `-ObjC` linker flag to the Xcode project during the iOS build.
- Android is unchanged.

## [4.0.0] - 2026-12-14

- Register Unity wrapper code 29 before the first Android scene loads, so the Android adapter reports its version as
  `29.x.x.x.x` instead of `5.x.x.x.x`.
- Switch the Android adapter from `io.github.tapmind-tech:customadapter-applovin:3.0.1` to
  `com.tapmind:tapmindsdk-adapter-applovin:5.4.1.0.1` (TapMind SDK 4.1.0, AppLovin SDK 13.6.4).
- iOS is unchanged: `TapMindALAdapter` 2.1.13.
