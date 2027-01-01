# Ludum46

Entry for the [Ludum Dare 46](https://ldjam.com/events/ludum-dare/46/looking-for-group) game jam.

# Release

[Looking for Group](https://apos.itch.io/lookingforgroup)

# Build

You need the .NET 10 SDK.

Desktop:

```
dotnet run --project Platforms/DesktopGL
```

Browser, which also needs `dotnet workload install wasm-tools`:

```
dotnet run --project Platforms/WebGL2
```

Android, which also needs `dotnet workload install android` and the Android SDK platform for API 36. Plug in a phone or start an emulator first:

```
dotnet build Platforms/Android -t:Run
```

If your Android SDK isn't where .NET looks for it, you can add `-p:AndroidSdkDirectory=<path>`.
