# MediaArchive

## Overview
A personal project to create front and back-end systems for self-hosting personal media.

Written in C# .Net 10.0.x

In the future: TypeScript and React for the front-end, Postgres for the DB.

## Motivation
Instead of seeing my personal pictures, music and video recordings, etc. spread across instagram, soundcloud, and tiktok, I wanted to create a centralized place where I can view and upload this content.

I used AI to generate a roadmap for me, and as a tool to find documentation for me because Google kind of sucks now. All code written is written by me, down to this README.

## API Use
From the root of the repository, `/MediaArchive/`
Build the solution:

```bash
dotnet build back-end/MediaArchive.slnx
```

Start the backend:
```bash
dotnet run --project back-end/MediaArchive.Api
```

## Unit and Integration Testing
Unit and integration automation testing is done via xUnit.

The API itself is found under `/MediaArchive/back-end/MediaArchive.Api` whereas tests are found in the respective `/MediaArchive/back-end/MediaArchive.Api.Tests` directory.

To run the tests, execute:
```
dotnet test back-end/MediaArchive.Api.Tests/MediaArchive.Api.Tests.csproj
```
