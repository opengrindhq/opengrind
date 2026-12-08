"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    # k is half the list, so summing every block from scratch is far too slow.
    return {"nums": [rng.int(-10_000, 10_000) for _ in range(N)], "k": 50_000}


def k_one_values(rng):
    # One-number blocks: the answer is the largest number, at the value limits.
    return {"nums": [rng.int(-10_000, 10_000) for _ in range(N)], "k": 1}


def small_k(rng):
    return {"nums": [rng.int(-10_000, 10_000) for _ in range(N)], "k": 3}
