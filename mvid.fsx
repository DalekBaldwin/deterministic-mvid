#r "nuget: System.Reflection.Metadata"

open System
open System.IO
open System.Reflection.Metadata
open System.Reflection.PortableExecutable

let getMvid refDll =
    use embeddedReader = new PEReader(File.OpenRead refDll)
    let sourceReader = embeddedReader.GetMetadataReader()
    let loc = sourceReader.GetModuleDefinition().Mvid
    let mvid = sourceReader.GetGuid(loc)
    printfn "%s %s at %s" (mvid.ToString()) refDll (DateTime.Now.ToString())

let refbefore = "Foo.ref.before.dll"
let refafter = "Foo.ref.after.dll"
let fullbefore = "Foo.full.before.dll"
let fullafter = "Foo.full.after.dll"

getMvid refbefore
getMvid refafter

getMvid fullbefore
getMvid fullafter
