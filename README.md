Repro for https://github.com/dotnet/fsharp/issues/19751

- Run build.ps1
- Execute mvid.fsx

Different MVIDs are produced for the reference assembly before and after touching Foo.fs and rebuilding. However, the full assembly in the root `obj` folder has the same MVID before and after.
