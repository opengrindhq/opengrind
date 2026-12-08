"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_row(rng):
    return {"nums": [rng.int(1, 1_000_000_000) for _ in range(N)], "max_c": rng.int(0, 2_000)}


def even_row(rng):
    # Every value is even, so every window has a GCD of at least 2 until changes break them.
    return {"nums": [2 * rng.int(1, 500_000_000) for _ in range(N)], "max_c": rng.int(0, 5_000)}


def full_row(rng):
    # Every value at the limit and no changes: the whole row qualifies.
    return {"nums": [1_000_000_000] * N, "max_c": 0}
