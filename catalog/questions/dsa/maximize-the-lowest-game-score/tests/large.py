"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000
M = 1_000_000_000


def random_points(rng):
    return {"points": [rng.int(1, 1_000_000) for _ in range(N)], "m": M}


def all_ones(rng):
    return {"points": [1] * N, "m": M}


def all_max(rng):
    # Every cell worth a million points, so the lowest score is far beyond 32-bit range.
    return {"points": [1_000_000] * N, "m": M}
