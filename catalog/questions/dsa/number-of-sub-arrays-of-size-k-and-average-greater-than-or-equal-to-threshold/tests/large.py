"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100000


def random_windows(rng):
    arr = [rng.int(1, 10000) for _ in range(N)]
    return {"arr": arr, "k": rng.int(1, 1000), "threshold": rng.int(0, 10000)}


def long_windows(rng):
    arr = [rng.int(1, 10000) for _ in range(N)]
    return {"arr": arr, "k": N // 2, "threshold": 5000}


def all_at_limit(rng):
    return {"arr": [10000] * N, "k": 1, "threshold": 10000}
