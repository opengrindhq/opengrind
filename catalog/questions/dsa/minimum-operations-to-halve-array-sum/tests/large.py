"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def random_values(rng):
    return {"nums": [rng.int(1, 10_000_000) for _ in range(N)]}


def all_max(rng):
    return {"nums": [10_000_000] * N}


def one_giant(rng):
    return {"nums": [10_000_000] + [rng.int(1, 3) for _ in range(N - 1)]}
