# Changelog

## [4.0.0] - 2026-12-14

- Register Unity wrapper code 29 before the first Android scene loads, so the Android adapter reports its version as
  `29.x.x.x.x` instead of `5.x.x.x.x`.
- Switch the Android adapter from `io.github.tapmind-tech:customadapter-applovin:3.0.1` to
  `com.tapmind:tapmindsdk-adapter-applovin:5.4.1.0.1` (TapMind SDK 4.1.0, AppLovin SDK 13.6.4).
- iOS is unchanged: `TapMindALAdapter` 2.1.13.
