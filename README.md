PushbulletSharp
===============

This is a simple pushbullet wrapper written in C#. You can easily add this library to your project via Nuget (https://www.nuget.org/packages/PushBulletSharp/).

There are examples of how to use the library in the test project included.

The library targets netstandard2.0 (.NET Framework 4.6.1 or later, .NET Core 2.0 or later) and net11.0. Build and test it with the .NET 11 SDK:

    dotnet build PushbulletSharp.sln
    dotnet test PushbulletSharp.sln

Tests that call the Pushbullet API are skipped unless the `PUSHBULLET_TEST_API_KEY` environment variable holds your API key.

### Using your own HttpClient

You can pass your own `HttpClient`, for example to configure a proxy or a timeout, or to replace the message handler in tests. It is used for every request, including the file upload to Amazon S3:

    var httpClient = new HttpClient();
    var client = PushbulletClient.Create("your-access-token", httpClient);

    // optional: a time zone for the returned dates and an end-to-end encryption password
    var encrypted = PushbulletClient.Create("your-access-token", httpClient, TimeZoneInfo.Local, "your-password");

In an SDK-style project that targets .NET Framework, code that uses `HttpClient` like this also needs `<Reference Include="System.Net.Http" />` in the project file; calls to the constructors do not.

The `HttpClient` belongs to you: the library never disposes or modifies it. Its `DefaultRequestHeaders` are also sent to the S3 upload address, so do not put your access token there.

For more documentation and examples, check out the [Wiki](https://github.com/adamyeager/PushbulletSharp/wiki) (updated as of 01/24/2018 for 3.1.0).

Subscribe to the PushbulletSharp channel for updates on releases: https://www.pushbullet.com/channel?tag=pushbulletsharp
