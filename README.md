PushbulletSharp
===============

This is a simple pushbullet wrapper written in C#. You can easily add this library to your project via Nuget (https://www.nuget.org/packages/PushBulletSharp/).

There are examples of how to use the library in the test project included.

The library targets netstandard2.0 (.NET Framework 4.6.1 or later). Build and test it with the .NET SDK:

    dotnet build PushbulletSharp.sln
    dotnet test PushbulletSharp.sln

Tests that call the Pushbullet API are skipped unless the `PUSHBULLET_TEST_API_KEY` environment variable holds your API key.

For more documentation and examples, check out the [Wiki](https://github.com/adamyeager/PushbulletSharp/wiki) (updated as of 01/24/2018 for 3.1.0).

Subscribe to the PushbulletSharp channel for updates on releases: https://www.pushbullet.com/channel?tag=pushbulletsharp
