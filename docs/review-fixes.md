# Review fixes

Baseline: clean `main` at `344237f42f4b859a300b7c5f238f028d74d672ef`; `build.cmd` and `build.sh` both have git mode `100755`.

Source: `2026-11-30_Devin-Fusion-GPT-6.2-Astra-High-Thinking+GPT-6.1-Terra-High-Thinking_FastReflection审核报告.md`, finding index.

| ID | Priority | Status | Change/evidence |
|---|---|---|---|
| COMP-1 | P0 | Fixed (batch 1) | Shared numeric execution now handles `char` and truncates fractional values toward zero; regression tests and exhaustive probe below. |
| COMP-2 | P0 | Fixed (batch 2) | Compiler-compatible member names and generic method definitions distinguish overloads and explicit interface members. |
| COMP-3 | P1 | Fixed (batch 3) | Null by-ref slots pass through to invokers for zero initialization; direct and bound calls tested on emit and reflection paths. |
| COMP-4 | P1 | Fixed (batch 5) | `HasRows` retains result-set existence after exhaustion, including when no earlier peek occurred. |
| COMP-5 | P1 | Fixed (batch 6) | A lazy asset index resolves the actual `FastReflection.dll` from `Skymly.FastReflection`, verified against the packed XML without an adjacent file. |
| API2-1 | P1 | Fixed (batch 2) | Delegate `Invoke` parameter and return docs resolve from the delegate type entry. |
| CORE3-7 | P1 | Fixed (batch 2) | Constructed generic properties map to the definition by metadata identity on modern and downlevel targets. |
| WRITE2-4 | P1 | Fixed (batch 3) | Typed instance setters reject by-value struct receivers; boxed, reference and static writes remain supported. |
| WRITE2-1/CORE1-2 | P1 | Fixed (batch 3) | Named writable by-ref parameters make candidates inapplicable; positional write-back and named `in` remain supported. |
| SEC-1/ENG1-4/ENG2-1/ENG3-1 | P1 | Fixed (batch 7) | The installed SDK starts the build under `global.json` with downloads blocked; an unavailable SDK reaches the download trap instead. |
| ENG1-1 | P1 | Fixed (batch 8) | Benchmark examples use explicit `--project` and framework selection; `--list flat` enumerates real benchmarks from the repository root. |
| ENG2-4 | P1 | Fixed (batch 7) | CLR assembly and file versions use the numeric version prefix while package versions retain prerelease labels. |
| CORE3-1 | P2 | Fixed (batch 5) | Default selection still includes all public Members; unreadable selected Members fail at `Create` before obtaining the source enumerator. |
| LIFE-1 | P2 | Fixed (batch 4) | Bound-cache misses copy caller-owned type arguments before storing the signature; cache hits do not clone them. |
| LIFE-2/API4-1 | P2 | Fixed (batch 4) | Member and member-name arrays are held behind reusable read-only views without mutable `SyncRoot` exposure. |
| API1-5 | P2 | Fixed (batch 5) | Null-buffer `GetBytes`/`GetChars` queries return the full column length after offset validation. |
| CORE2-1 | P2 | Fixed (batch 3) | Constructor factories reject open generic declaring types at creation. |
| ENG1-2 | P2 | Fixed (batch 8) | Generated CI invokes `Test Coverage Pack` on both runners without build credentials. |
| ENG1-3 | P2 | Fixed (batch 8) | Fixed independent control cohort replaces the mutable report-only anchor; baseline and 25% tolerance are unchanged. |
| ENG2-5 | P2 | Fixed (batch 7) | Build and AOT smoke audit transitive dependencies with NU1903/NU1904 gates; patched dependency and AOT runtime versions are selected. |
| API3-4 | P3 | Fixed (batch 3) | README describes the actual ordinary-reflection span fallback and successful write-back. |
| CORE3-3 | P3 | Fixed (batch 6) | NuGet version precedence selects a release over its prereleases and `rc.10` over `rc.2`, independently of directory creation order. |

## Batch 1 evidence

- `dotnet test tests/FastReflection.Tests/FastReflection.Tests.csproj -f net10.0 --filter FullyQualifiedName~BoundCallTests`: before, exit 1, 26 failed and 112 passed; after, exit 0, 138 passed. The pre-fix failures include `char` to `double`/`decimal`, `float` to `char`, and `double` to `int` rounding instead of truncation. Logs: `artifacts/review-fixes/batch1-test-red.log` and `artifacts/review-fixes/batch1-test-green.log`.
- `dotnet run --project artifacts/review-fixes/char-double-probe/char-double-probe.csproj -f net10.0`: before, exit 1, 65,536 thrown and 0 mismatched; after, exit 0, 0 thrown and 0 mismatched across all 65,536 `char` values. Logs: `artifacts/review-fixes/batch1-probe-red.log` and `artifacts/review-fixes/batch1-probe-green.log`; probe source is in the same directory.
- `git diff --check`: exit 0.

## Batch 2 evidence

- `dotnet test tests/FastReflection.XmlDocs.Tests/FastReflection.XmlDocs.Tests.csproj -f net10.0 --filter FullyQualifiedName~XmlDocsTests`: before, exit 1, 7 failed and 39 passed; after, exit 0, 46 passed. The failures covered the wrong generic-overload summary, generic method definitions and constructions, explicit interface methods, closed generic indexers, and delegate parameter and return docs. Logs: `artifacts/review-fixes/batch2-test-red-net10.log` and `artifacts/review-fixes/batch2-test-green-net10.log`.
- The same test command with `-f net472` passed after the fix: exit 0, 45 passed, using the `net462` satellite. Log: `artifacts/review-fixes/batch2-test-green-net472.log`.
- The compiler-generated XML entries used by these tests are saved in `artifacts/review-fixes/batch2-generated-entries.xml`.
- `dotnet build src/FastReflection.XmlDocs/FastReflection.XmlDocs.csproj -f netstandard2.0`: exit 0, 0 warnings and 0 errors. Log: `artifacts/review-fixes/batch2-build-netstandard20.log`.
- `git -c core.whitespace=cr-at-eol diff --check`: exit 0. The command-local setting preserves and recognizes the existing CRLF format of `XmlDocsExtensions.cs`; default `git diff --check` reports the added CRLF lines as trailing whitespace.

## Batch 3 evidence

- `dotnet test tests/FastReflection.Tests/FastReflection.Tests.csproj -f net10.0 --filter 'FullyQualifiedName~ContractTests|FullyQualifiedName~BoundCallTests'`: before, exit 1, 13 failed and 255 passed; after, exit 0, 268 passed. The failures covered null by-ref struct initialization, named writable by-ref binding, typed struct instance setters and open generic constructor factories. Logs: `artifacts/review-fixes/batch3-test-red-net10.log` and `artifacts/review-fixes/batch3-test-green-net10.log`.
- The same test command with `-f net472` passed after the fix: exit 0, 254 passed, using the `net462` library. Null by-ref struct slots were zero-initialized on both runtimes, including direct and bound calls on emit and reflection paths. Log: `artifacts/review-fixes/batch3-test-green-net472.log`.
- Span fallback route checked in `AccessorEmitter.CreateSpanInvoker` and `ReflectionFallback.InvokeSpanCore` / `InvokeUnwrapped`: arguments are copied and converted, `MethodBase.Invoke` or allocating `ConstructorInfo.Invoke` is called, and writable by-ref slots are copied back only after success.
- `git -c core.whitespace=cr-at-eol diff --check`: exit 0.

## Batch 4 evidence

- `dotnet run --project artifacts/review-fixes/cache-probe`: before, exit 1, `System.Int32,System.String,System.Int32; 1,2,3`; after, exit 0, `System.Int32,System.String,System.Int32; 1,2,2`. The one-off probe reflects the cache count; permanent tests do not inspect internal state. Logs: `artifacts/review-fixes/batch4-cache-red.log` and `artifacts/review-fixes/batch4-cache-green.log`.
- `dotnet test tests/FastReflection.Tests/FastReflection.Tests.csproj -f net10.0 --filter FullyQualifiedName~TypeAccessorTests`: before, exit 1, 2 failed and 16 passed; after, exit 0, 18 passed. Logs: `artifacts/review-fixes/batch4-test-red-net10.log` and `artifacts/review-fixes/batch4-test-green-net10.log`.
- The same test command with `-f net472` passed after the fix: exit 0, 18 passed, using the `net462` library. Log: `artifacts/review-fixes/batch4-test-net472.log`.
- `git -c core.whitespace=cr-at-eol diff --check`: exit 0.

## Batch 5 evidence

- `dotnet test tests/FastReflection.ObjectReader.Tests/FastReflection.ObjectReader.Tests.csproj -f net10.0`: before, exit 1, 10 failed and 26 passed; after, exit 0, 36 passed. Failures covered unreadable default/explicit selections, `HasRows` after EOF, and null-buffer length queries. Logs: `artifacts/review-fixes/batch5-test-red-net10.log` and `artifacts/review-fixes/batch5-test-green-net10.log`.
- The same test command with `-f net472` passed after the fix: exit 0, 36 passed, using the `net462` library. Log: `artifacts/review-fixes/batch5-test-net472.log`.
- Differential tests compare `GetBytes` and `GetChars` against `DataTableReader` for nonzero data and buffer offsets; null-buffer lengths are the full 5 bytes and 4 characters. Existing string slicing and offset validation remain covered.
- Both `Create` overloads and the satellite README document the earlier failure and explicit readable-member selection; the current public API spec clarifies that the default still selects all public Members.
- `git -c core.whitespace=cr-at-eol diff --check`: exit 0.

## Batch 6 evidence

- `dotnet test tests/FastReflection.XmlDocs.Tests/FastReflection.XmlDocs.Tests.csproj -f net10.0 --filter FullyQualifiedName~ExternalNuGet`: before, exit 1, 3 failed and 3 passed; after, exit 0, 7 passed. The red run selected `1.0.0-alpha` instead of `1.0.0-rc.10` in both creation orders and missed a differently named package. Logs: `artifacts/review-fixes/batch6-test-red-net10-r2.log` and `artifacts/review-fixes/batch6-test-green-net10.log`. The green run additionally verifies different public key tokens.
- A real `dotnet pack` of the core produced `artifacts/review-fixes/batch6-pack/Skymly.FastReflection.0.1.0.nupkg`; its `lib` assets were extracted under the nuspec's lowercase `skymly.fastreflection/0.1.0` in `artifacts/review-fixes/batch6-cache/`. The isolated probe loads `FastReflection.dll` from bytes and has no `FastReflection.xml` in its base directory. Before, exit 1: automatic summary empty, explicit path correct, disabled lookup empty; after, exit 0: automatic and explicit summaries match the separately parsed packaged XML, disabled lookup empty. Probe source and outputs: `artifacts/review-fixes/batch6-probe/`, `batch6-probe-red.log`, and `batch6-probe-green.log`.
- `dotnet pack src/FastReflection.XmlDocs/FastReflection.XmlDocs.csproj -c Release -o artifacts/review-fixes/batch6-xmldocs-pack`: exit 0 with `net462`, `netstandard2.0`, `net8.0`, and `net10.0` assets and `NuGet.Versioning` 6.14.3 in every dependency group. The NuGet.Versioning 6.14.3 package supplies a dependency-free netstandard2.0 asset. Log: `artifacts/review-fixes/batch6-xmldocs-pack.log`.
- The full XmlDocs test project passed on net472: exit 0, 45 passed, using the net462 satellite. Log: `artifacts/review-fixes/batch6-test-net472.log`.
- `git -c core.whitespace=cr-at-eol diff --check`: exit 0.

## Batch 7 evidence

- Offline bootstrap with installed SDK 10.0.303 and a `curl` trap: before, exit 7 from the download branch; after, `CI=true bash ./build.sh --plan` exits 0 without invoking `curl`. A fake failing `dotnet --version` reaches the trap and exits 7. A separate isolated harness verifies pinned `--version 10.0.100` and unpinned `--channel STS` with paths containing spaces. PowerShell `--plan` succeeds when started outside the repository and restores the caller's location. Logs: `batch7-bootstrap-red.log`, `batch7-bootstrap-plan.log`, `batch7-bootstrap-fake-r2.log`, `batch7-bootstrap-harness.log`, and `batch7-powershell-plan-r2.log` in `artifacts/review-fixes/`. Both scripts remain git mode `100755`.
- `dotnet msbuild ... -p:Version=1.0.0-rc.1 -getProperty:PackageVersion,AssemblyVersion,FileVersion`: before, MSB4184 and exit 1; after, `1.0.0-rc.1`, `1.0.0.0`, `1.0.0`. Stable `0.1.0` remains `0.1.0`, `0.0.0.0`, `0.1.0`. Actual release packs in `batch7-pack-rc/` and `batch7-pack-stable/` were inspected for nuspec and DLL versions; results are in `batch7-pack-inspection.log`.
- Build graph before: Nuke.Common 10.1.0, NuGet.Packaging 6.12.1 (GHSA-g4vj-cjjj-v7hg), Crypto.Xml 9.0.0 (multiple high advisories), and Crypto.Pkcs 9.0.6 (GHSA-846f-f764-76mx and GHSA-2fmv-rv2c-59x7). The old graph fails `NU1903` as errors. After: NuGet.Packaging 6.12.5 and Crypto.Xml/Pkcs 9.0.21, force restore exits 0 without audit warnings; `dotnet build build/_build.csproj --no-restore` exits 0. Red/green restore logs and assets are saved as `batch7-build-*-red*` and `batch7-build-*-after*`; the gate log is `batch7-gate-red.log`.
- Smoke graph before: ILCompiler 8.0.30/10.0.11 (GHSA-p3jp-9v83-76w9). After: ILCompiler, ILLink and Linux runtime assets align at 8.0.33/10.0.14; force restore, including a `linux-x64` restore, exits 0 without audit warnings. The RID restore recovered from a transient package-download timeout. Logs and assets: `batch7-smoke-*-red*`, `batch7-smoke-*-after*`, and `batch7-smoke-*-rid*`.
- WSL Ubuntu 24.04 SDK 10.0.404 was installed to `/home/dev/.local/fastreflection-aot-sdk-10.0.404` from the official Linux tarball after SHA-512 verification against Microsoft release metadata. GCC 13, zlib, `ar`, and `objcopy` were checked without running AOT; the 8.0.33/10.0.14 ILCompiler targets support GCC fallback. The newer SDK reports compiler versions 8.0.34/10.0.15 with no `RuntimeFrameworkVersion` override. Logs: `batch7-wsl-setup.log` and `batch7-wsl-new-sdk-hook-r2.log`.
- `git -c core.whitespace=cr-at-eol diff --check`: exit 0.

## Batch 8 evidence

- Baseline provenance: CI run `40330682259`, commit `79e46fe8fde9211aae6befa44dfeb909a11460ad`, artifact `12654688660` (`artifacts/review-fixes/ci-12654688660.zip`, SHA-256 `8f1566428d92a60b830dfe08ad9f8b1d3e47543e796c0b3c77cda5c76053b2d2`), with 13 gated means. The independent five-control net472 anchor reconstructed to `67.43705973654204` versus stored `67.43705973654197`; eight-control net8.0 to `10.727407437955218` versus stored `10.727407437955215`.
- The old gate passed both machine-wide 2× scaling and FastReflection-only 1.35× scaling. The corrected gate passes machine-wide 2× scaling and rejects FastReflection-only 1.35× scaling for all 13 rows. Logs: `artifacts/review-fixes/anchor-{red,green}-{machine,library}.log`; probe: `artifacts/review-fixes/anchor_probe.py`. Baseline, generated publish workflow, and benchmark workflow hashes are unchanged (`batch8-prior-hashes.txt`).
- `./build.cmd --generate-configuration GitHubActions_ci --host GitHubActions` exited 0. Generated Windows and Ubuntu jobs invoke `Test Coverage Pack` without `GITHUB_TOKEN`; uploads are artifacts only. `EnablePackageValidation` remains enabled and `Pack` invokes `CheckPackedAssemblyIdentity`. Log: `batch8-generate-ci.log`.
- The documented `--project` command with `--list flat` exited 0 on net8.0 and net472 (28 and 24 rows); an extra net10.0 listing exited 0 with 28 rows. DotNext's two rows are present on both modern legs and absent on net472. The old root `-p` form exited 1 with NETSDK1174 and “project not found”. Logs: `batch8-list-net8.log`, `batch8-list-net472.log`, `batch8-list-net10.log`, and `batch8-old-command.log`.
- Current spec and agent guidance describe ordinary reflection span fallback, successful ref/out write-back, and numeric `FileVersion`; historical ADRs are unchanged.
- `git -c core.whitespace=cr-at-eol diff --check`: exit 0.

## Integrated acceptance

All four requested Windows commands exited **0** on the same integrated working tree: `dotnet build FastReflection.slnx` (0 warnings, 0 errors), `build.cmd Test Coverage`, `build.cmd Pack`, and `build.cmd Benchmark`. The `.cmd` entries ran through `cmd.exe /d /c`. Evidence: `artifacts/review-fixes/integrated-{build,test,pack,benchmark}.log` and `integrated-windows-status.log` in that directory. The commands did not publish packages or dispatch workflows.

| Test project | net472 | net6.0 | net8.0 | net10.0 | Passed / failed / skipped / total |
|---|---:|---:|---:|---:|---|
| FastReflection.Tests | 361 | 362 | 391 | 391 | 1505 / 0 / 0 / 1505 |
| FastReflection.ObjectReader.Tests | 36 | 36 | 36 | 36 | 144 / 0 / 0 / 144 |
| FastReflection.XmlDocs.Tests | 45 | 45 | 45 | 52 | 187 / 0 / 0 / 187 |
| Total | 442 | 443 | 472 | 479 | 1836 / 0 / 0 / 1836 |

Every TFM cell is the number of tests passed and the total for that leg; no tests failed or were skipped. The table counts `Test Coverage` once, not its repetition as a dependency of `Pack`. The coverage unions from both invocations agree:

| Shipped assembly | Covered / total lines | Coverage |
|---|---:|---:|
| FastReflection | 1848 / 1988 | 92.96% |
| FastReflection.ObjectReader | 181 / 181 | 100.00% |
| FastReflection.XmlDocs | 365 / 381 | 95.80% |

All three local `0.1.0` nupkgs passed package validation. Each contains its expected assembly for all four shipped TFMs. Across the 12 DLLs, all PE headers set `StrongNameSigned`, each signature slot contains a nonzero signature, and every public key token is `0cc6f8eb6bcf7428`. `sn.exe -q -vf` also passed on all 12 extracted DLLs (`artifacts/review-fixes/integrated-strongname.log`). This verifies assembly identity, not NuGet publisher signing.

| Benchmark leg | Measured | Gated | Report only | Worst gated change vs normalized baseline |
|---|---:|---:|---:|---|
| net472 | 24 | 6 | 18 | -1.74% (`FastReflection_Invoker`) |
| net8.0 | 28 | 7 | 21 | +12.77% (`FastReflection_Invoker`) |
| net10.0 | 28 | 0 | 28 | No baseline section |

The six common gated `MemberAccessBenchmarks` rows are `FastReflection_Getter`, `FastReflection_Invoker`, `TypeAccessor_ByName`, `TypeAccessor_ByOrdinal`, `TryParse_ObjectArray`, and `TryParse_Ref`. `net8.0` also gates `FastReflection_SpanInvoker`. Every other row is report only. Baseline, 25% tolerance and the shipped signing key are unchanged.

On WSL Ubuntu 24.04 x86-64, both `net8.0` and `net10.0` smoke apps were actually published for `linux-x64` and their native executables run. Each passed all 11 scenarios, including `dynamic-code-unavailable`, and returned 0. Logs: `artifacts/review-fixes/integrated-linux-net8.log` and `artifacts/review-fixes/integrated-linux-net10.log`.
