"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_values(rng):
    arr = [rng.int(1, 10**9) for _ in range(100_000)]
    return {"arr": arr, "k": rng.int(0, 100_000)}


def few_values(rng):
    arr = [rng.int(1, 3_000) for _ in range(100_000)]
    return {"arr": arr, "k": rng.int(1, 60_000)}


def skewed_values(rng):
    # One heavy value and 40,000 singletons, shuffled so the order gives nothing away.
    arr = [10**9] * 60_000 + [10**9 - i for i in range(1, 40_001)]
    rng.shuffle(arr)
    return {"arr": arr, "k": rng.int(30_000, 100_000)}
