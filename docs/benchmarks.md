# Benchmark Gate & Baseline Workflow

Details for the Nuke `Benchmark` target and `benchmarks/baseline.json` regression gate.

## Running Benchmarks

```powershell
# Ad-hoc BenchmarkDotNet run:
dotnet run -c Release --project benchmarks/FastReflection.Benchmarks -f net8.0 -- --job short --filter '*'

# CI regression gate (per-TFM -> artifacts/benchmarks/<tfm>/):
./build.cmd Benchmark
```

Useful overrides: `--benchmark-tolerance`, `--benchmark-filter` (glob subset), and `--benchmark-skip-run` (evaluate or update against existing artifacts without re-measuring).

## Gated Rows & Anchor Normalization

- `benchmarks/baseline.json` defines the gated set: FastReflection library rows (`MemberAccessBenchmarks` minus BCL/direct rows: `DirectCall`, `PropertyInfo_GetValue`, `MethodInfo_Invoke`, `BclMethodInvoker_Invoke`, `TryParse_Direct`). Missing gated rows also fail the gate.
- `ReferenceLibraryBenchmarks` rows are reported for comparison and never gated. `DotNext.Reflection` comparison rows appear on both `net8.0` and `net10.0`.
- **Normalization math**: The [fixed independent controls and calibration provenance](../benchmarks/README.md#the-gate) define each anchor. A gated row fails above the 25% tolerance when:

  `mean / actualAnchor > baselineMean / baselineAnchor * 1.25`

- `net10.0` has no baseline section and remains report-only until a deliberate baseline refresh.

## Refreshing `baseline.json` from CI

Calibrate baselines against hosted CI runners rather than local developer hardware:

1. Use an existing benchmark run on a PR or main; the separate benchmark workflow uploads its reports unless cancelled.
2. Download the artifact (`gh run download <run-id> -n benchmarks`) and place the report trees under `artifacts/benchmarks/<tfm>/`.
3. Run `./build.cmd Benchmark --update-baseline --benchmark-skip-run`, review the `benchmarks/baseline.json` diff, and open a PR.
