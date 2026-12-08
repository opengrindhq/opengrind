"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 40_000


def dense_random(rng):
    # Small coin values, so the run keeps growing and the answer is large.
    return {"coins": [rng.int(1, 600) for _ in range(N)]}


def chain_growth(rng):
    # Each coin is at most the run so far, so the run only grows. The answer reaches hundreds of millions.
    coins = []
    reach = 1
    for _ in range(N):
        c = rng.int(1, min(reach, N))
        coins.append(c)
        reach += c
    return {"coins": coins}


def all_max_coins(rng):
    # Every coin at the value limit: the run stops at once, at 1.
    return {"coins": [N] * N}


def all_ones(rng):
    # The most coins possible, all worth 1: every amount up to N is makeable.
    return {"coins": [1] * N}
