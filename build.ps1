$root = $PSScriptRoot

dotnet restore $root/Foo.fsproj
dotnet msbuild -target:BuildBefore $root/Foo.fsproj
dotnet msbuild -target:BuildAfter $root/Foo.fsproj
