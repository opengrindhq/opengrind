"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def max_front(rng):
    return {"head": [rng.int(-10**9, 10**9) for _ in range(N)], "value": rng.int(-10**9, 10**9), "k": 0}


def max_end(rng):
    return {"head": [rng.int(-10**9, 10**9) for _ in range(N)], "value": rng.int(-10**9, 10**9), "k": N}


def max_middle(rng):
    return {"head": [rng.int(-10**9, 10**9) for _ in range(N)], "value": rng.int(-10**9, 10**9), "k": rng.int(1, N - 1)}
