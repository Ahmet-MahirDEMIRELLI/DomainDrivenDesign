```

BenchmarkDotNet v0.15.2, Windows 11 (10.0.26100.6584/24H2/2024Update/HudsonValley)
11th Gen Intel Core i7-11800H 2.30GHz, 1 CPU, 16 logical and 8 physical cores
.NET SDK 9.0.302
  [Host]     : .NET 9.0.9 (9.0.925.41916), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI
  DefaultJob : .NET 9.0.9 (9.0.925.41916), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI


```
| Method     | Mean     | Error    | StdDev   | Ratio | RatioSD |
|----------- |---------:|---------:|---------:|------:|--------:|
| Equals     | 83.59 μs | 1.599 μs | 1.903 μs |  1.00 |    0.03 |
| IEquatable | 80.33 μs | 1.557 μs | 2.330 μs |  0.96 |    0.04 |
