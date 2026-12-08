"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def all_max(rng):
    # Every value at the top of the range, and k at a billion: running totals pass 32-bit limits.
    return {"nums": [100_000] * N, "k": 1_000_000_000}


def random_row(rng):
    return {"nums": [rng.int(-100_000, 100_000) for _ in range(N)], "k": rng.int(1, 3_000_000)}


def zigzag(rng):
    # Two large positives, then a large negative, repeated. Only a long run reaches the target.
    return {"nums": [-100_000 if i % 3 == 2 else 100_000 for i in range(N)], "k": 1_000_000_000}
