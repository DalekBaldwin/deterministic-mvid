Repro for https://github.com/dotnet/fsharp/issues/19751

- Run build.ps1
- Execute mvid.fsx

Different MVIDs are produced for the reference assembly before and after touching Foo.fs and rebuilding. However, the full assembly in the root `obj` folder has the same MVID before and after.

Sample binary diff shows variation in three places:

![Diff 1](diff1.png)

![Diff 2](diff2.png)
