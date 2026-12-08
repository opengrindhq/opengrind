"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def big_random(rng):
    return {"head": [rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N)], "position": rng.int(0, N - 1)}


def big_front(rng):
    return {"head": [rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N)], "position": 0}


def big_last(rng):
    return {"head": [rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N)], "position": N - 1}
