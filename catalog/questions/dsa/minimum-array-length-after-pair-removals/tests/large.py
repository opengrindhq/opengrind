"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def dominant_run(rng):
    # One value fills 60,000 of the slots; the other 40,000 are random. Sorted, as the statement requires.
    rest = [rng.int(1, 1_000_000_000) for _ in range(N - 60_000)]
    return {"nums": sorted([7] * 60_000 + rest)}


def spread_values(rng):
    # Random values across the whole range, so no value repeats much.
    return {"nums": sorted(rng.int(1, 1_000_000_000) for _ in range(N))}


def half_and_half(rng):
    # Two values split the list exactly in half.
    return {"nums": [100] * (N // 2) + [200] * (N // 2)}


def small_values(rng):
    # Few distinct values, so every value repeats many times.
    return {"nums": sorted(rng.int(1, 40) for _ in range(N - 1))}
