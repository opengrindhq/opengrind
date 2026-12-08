"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_row(rng):
    return {"nums": [rng.int(1, 10**9) for _ in range(N)]}


def chain_pool(rng):
    # Square chains from 2, 3 and 5 that stay under 10^9. Values repeat often, so long good subsets exist.
    pool = [2, 4, 16, 256, 65536, 3, 9, 81, 6561, 43046721, 5, 25, 625, 390625]
    return {"nums": [pool[rng.int(0, len(pool) - 1)] for _ in range(N)]}


def ones_row(rng):
    return {"nums": [1] * N}
