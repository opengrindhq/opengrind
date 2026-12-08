"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def random_list(rng):
    return {"nums": [rng.int(-10_000_000, 10_000_000) for _ in range(N)], "k": rng.int(0, 10_000_000)}


def dense_list(rng):
    # Only 100 possible values in 10,000 entries: many repeats and many pairs.
    return {"nums": [rng.int(0, 99) for _ in range(N)], "k": rng.int(0, 5)}


def all_equal_list(rng):
    # Every entry at the top of the range: one value, so at most one pair, at gap 0.
    return {"nums": [10_000_000] * N, "k": 0}
