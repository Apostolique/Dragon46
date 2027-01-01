using System;
using System.Runtime.Versioning;
using GameProject;
using MonoGame.Runtime.Browser.WebGL2;

[assembly: SupportedOSPlatform("browser")]

var game = new GameRoot();
game.Content = new BrowserContent(game.Services, game.Content.RootDirectory);
// Sleeping blocks the whole page, and a page that isn't focused counts as inactive.
game.InactiveSleepTime = TimeSpan.Zero;

await BrowserGame.RunAsync(game);
