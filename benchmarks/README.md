# Benchmarks

BenchmarkDotNet suite for `Skymly.FastReflection`, run under `--job short` on the `net472;net8.0;net10.0` legs. Two classes:

- `MemberAccessBenchmarks` — the FastReflection rows plus BCL/direct comparison rows (`DirectCall`, `PropertyInfo_GetValue`, `MethodInfo_Invoke`, `BclMethodInvoker_Invoke`, `TryParse_Direct`).
- `ReferenceLibraryBenchmarks` — the same operations measured against the libraries 1.0 was scoped against: fast-member accessor get/set and the `ObjectReader` feed, Dynamitey invoke/get/set/convert by name, Namotion `GetXmlDocsSummary`, DotNext.Reflection `Unreflect`/invoker. `DotNext.Reflection` has no .NET Framework asset, so its rows exist on net8.0+ legs only.

## Running

```bash
dotnet run -c Release --project benchmarks/FastReflection.Benchmarks -f net8.0 -- --job short --filter '*'
```

The CI `benchmark` workflow (windows-latest) runs `./build.cmd Benchmark`, which executes `--job short` per leg into `artifacts/benchmarks/<tfm>/` and then applies the regression gate.

## The gate

`benchmarks/baseline.json` is the gate set: the FastReflection library rows of `MemberAccessBenchmarks` only. A gated row fails when its mean is more than **25% slower** than the baseline.

Raw means are never compared directly — hosted-runner whole-VM speed factors swing 1.3–1.8× between runs. A fixed, independent control cohort supplies each leg's geometric-mean **anchor**; the gate compares `mean/actualAnchor` against `baselineMean/baselineAnchor`. The common controls are `MemberAccessBenchmarks.PropertyInfo_GetValue`, `MemberAccessBenchmarks.MethodInfo_Invoke`, `MemberAccessBenchmarks.TryParse_Direct`, `ReferenceLibraryBenchmarks.FastMember_AccessorGet`, and `ReferenceLibraryBenchmarks.FastMember_AccessorSet`. The net8.0 and net10.0 legs also use `MemberAccessBenchmarks.BclMethodInvoker_Invoke`, `ReferenceLibraryBenchmarks.DotNext_Invoker`, and `ReferenceLibraryBenchmarks.DotNext_Unreflect`.

The cohort reconstructs the committed anchors from CI run `40330682259` at `79e46fe8fde9211aae6befa44dfeb909a11460ad`, artifact `12654688660` (SHA-256 `8f1566428d92a60b830dfe08ad9f8b1d3e47543e796c0b3c77cda5c76053b2d2`). Near-zero `DirectCall` was omitted at calibration. Other and new comparison rows remain report-only and cannot change the cohort; changing it requires deliberate baseline recalibration.

`ReferenceLibraryBenchmarks` rows are **reported, never gated** — they exist so a reviewer can see the comparison, not to hold a budget.

## Refreshing the baseline

Deliberate maintainer action, never silent drift: `./build.cmd Benchmark --update-baseline`, review the diff, PR it. From CI instead of a dev box: run the `benchmark` workflow, `gh run download <run-id> -n benchmarks`, place the report trees at `artifacts/benchmarks/<tfm>/`, then `./build.cmd Benchmark --update-baseline --benchmark-skip-run` writes `baseline.json` from those reports without re-measuring. Useful overrides: `--benchmark-tolerance`, `--benchmark-filter`, `--benchmark-skip-run`.
