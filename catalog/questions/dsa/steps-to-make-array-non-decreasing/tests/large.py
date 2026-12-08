"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def creeping_tail(rng):
    # A huge pair at the front, then small values in rising order. Each step removes only the first small value.
    return {"nums": [10**9 - 1, 10**9] + list(range(1, 99999))}


def random_large(rng):
    return {"nums": [rng.int(1, 1_000_000_000) for _ in range(100_000)]}


def few_values(rng):
    return {"nums": [rng.int(1, 3) for _ in range(100_000)]}
