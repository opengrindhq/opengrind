"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_large(rng):
    return {"fruits": [rng.int(1, 10**9) for _ in range(N)], "baskets": [rng.int(1, 10**9) for _ in range(N)]}


def small_range(rng):
    return {"fruits": [rng.int(1, 1000) for _ in range(N)], "baskets": [rng.int(1, 1000) for _ in range(N)]}


def ladder(rng):
    # Fruit i needs a basket of at least i, and the baskets shrink from left to right.
    return {"fruits": list(range(1, N + 1)), "baskets": list(range(N, 0, -1))}
