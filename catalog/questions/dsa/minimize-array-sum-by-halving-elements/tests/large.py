"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def random_big(rng):
    return {"nums": [rng.int(1, 1_000_000_000) for _ in range(N)], "k": N}


def all_max(rng):
    # Every element at the limit, with as many operations as allowed.
    return {"nums": [1_000_000_000] * N, "k": N}


def small_values_big(rng):
    return {"nums": [rng.int(1, 50) for _ in range(N)], "k": 7_000}
