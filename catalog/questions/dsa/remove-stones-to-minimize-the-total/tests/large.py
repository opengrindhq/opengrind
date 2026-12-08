"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100000
K = 100000


def random_piles(rng):
    return {"piles": [rng.int(1, 10000) for _ in range(N)], "k": K}


def all_top(rng):
    return {"piles": [10000] * N, "k": K}


def mostly_ones(rng):
    piles = [1] * N
    for _ in range(50):
        piles[rng.int(0, N - 1)] = rng.int(5000, 10000)
    return {"piles": piles, "k": K}
