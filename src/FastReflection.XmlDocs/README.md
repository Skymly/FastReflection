# Skymly.FastReflection.XmlDocs

XML documentation file reads for reflection objects — summary, remarks, tag, element and parameter docs on `MemberInfo`/`Type`/`ParameterInfo`/`Assembly`. Satellite of [Skymly.FastReflection](https://github.com/Skymly/FastReflection).

```csharp
using FastReflection.XmlDocs;

var summary = typeof(Person).GetXmlDocsSummary();
var remarks = method.GetXmlDocsRemarks();
var element = method.GetXmlDocsElement();          // the member's XElement
var example = method.GetXmlDocsTag("example");     // one named tag's inner XML
var paramDoc = method.GetParameters()[0].GetXmlDocs();
var asmDoc = typeof(Person).Assembly.GetXmlDocsElement();

// override the resolved file, or disable the NuGet-cache fallback
var options = new XmlDocsOptions { PathToXmlFile = path, ResolveExternalXmlDocs = false };
```

XML files resolve beside the member's assembly (or via `XmlDocsOptions.PathToXmlFile`); parsed files are cached per assembly and release with it. A missing or malformed file yields empty strings and null elements, never an exception.

Resolution prefers an explicit path, then a file beside the assembly, then the application base directory, and finally the enabled NuGet cache fallback. The same-name package is searched first, with NuGet version precedence and deterministic paths. If it misses, a lazy per-cache-root snapshot indexes only paired DLL/XML assets under package `lib` and `ref` framework directories; candidates are ordered by NuGet version, matching target framework, and ordinal path, and the DLL's assembly name and public key token must match.
