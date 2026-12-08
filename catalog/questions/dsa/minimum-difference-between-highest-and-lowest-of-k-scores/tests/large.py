"""Generators for large tests. Uses harness rng methods."""

N = 1000


def large_sorted(rng):
    return {"nums": [i * 100 for i in range(N)], "k": 50}


def large_random(rng):
    return {"nums": [rng.int(0, 100_000) for _ in range(N)], "k": rng.int(2, N)}
