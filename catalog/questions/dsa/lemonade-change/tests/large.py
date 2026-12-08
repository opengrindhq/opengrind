"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_bills(rng):
    coins = [5, 10, 20]
    return {"bills": [coins[rng.int(0, 2)] for _ in range(N)]}


def all_fives(rng):
    return {"bills": [5] * N}


def cycle(rng):
    # Two $5s, a $10, then a $20 paid back with the $10 and a $5. The till never runs short.
    return {"bills": [5, 5, 10, 20] * (N // 4)}
