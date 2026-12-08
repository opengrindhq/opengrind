"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def random_values(rng):
    return {"nums": [rng.int(-10**9, 10**9) for _ in range(N)]}


def climbing(rng):
    return {"nums": [i * 10_000 - 500_000_000 for i in range(N)]}


def alternate_extremes(rng):
    return {"nums": [10**9 if i % 2 == 0 else -10**9 for i in range(N)]}
