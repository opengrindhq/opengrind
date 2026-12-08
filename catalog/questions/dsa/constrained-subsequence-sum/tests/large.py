"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_wide(rng):
    return {"nums": [rng.int(-10_000, 10_000) for _ in range(N)], "k": rng.int(1, N)}


def all_max(rng):
    # Every value at the top of the range, with the window as wide as the array: the answer is the whole sum.
    return {"nums": [10_000] * N, "k": N}


def alternating(rng):
    return {"nums": [10_000 if i % 2 == 0 else -10_000 for i in range(N)], "k": 2}


def all_negative_wide(rng):
    return {"nums": [rng.int(-10_000, -1) for _ in range(N)], "k": rng.int(1, N)}
