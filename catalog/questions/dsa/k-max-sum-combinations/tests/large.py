"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_max(rng):
    a = [rng.int(-10**9, 10**9) for _ in range(N)]
    b = [rng.int(-10**9, 10**9) for _ in range(N)]
    return {"a": a, "b": b, "k": N}


def random_small_k(rng):
    a = [rng.int(-10**4, 10**4) for _ in range(N)]
    b = [rng.int(-10**4, 10**4) for _ in range(N)]
    return {"a": a, "b": b, "k": 50}


def full_equal(rng):
    return {"a": [10**9] * N, "b": [10**9] * N, "k": N}
