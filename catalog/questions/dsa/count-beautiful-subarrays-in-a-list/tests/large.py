"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def small_values(rng):
    # Only four values, so many runs cancel out and the answer is large.
    return {"nums": [rng.int(0, 3) for _ in range(N)]}


def random_full(rng):
    return {"nums": [rng.int(0, 1_000_000) for _ in range(N)]}


def all_max(rng):
    # Every entry at the limit: every even-length run is balanced.
    return {"nums": [1_000_000] * N}
