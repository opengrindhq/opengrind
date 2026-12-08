"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000


def random_squares(rng):
    # Side up to 140,000 keeps the sum of l * l under 10^15 even if every side is the largest.
    return {"squares": [[rng.int(0, 10**9), rng.int(0, 10**9), rng.int(1, 140_000)] for _ in range(N)]}


def crowded_squares(rng):
    return {"squares": [[rng.int(0, 1000), rng.int(0, 1000), rng.int(1, 1000)] for _ in range(N)]}


def unit_scatter(rng):
    return {"squares": [[rng.int(0, 10**9), rng.int(0, 10**9), 1] for _ in range(N)]}
