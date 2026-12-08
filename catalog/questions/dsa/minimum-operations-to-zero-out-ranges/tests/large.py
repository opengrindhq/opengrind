"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 10**9
COUNT = 100000


def random_queries(rng):
    queries = []
    for _ in range(COUNT):
        low = rng.int(1, LIMIT - 1)
        queries.append([low, rng.int(low + 1, LIMIT)])
    return {"queries": queries}


def wide_queries(rng):
    # Every range starts near 1 and ends near the limit, so each one spans every digit block.
    queries = []
    for _ in range(COUNT):
        queries.append([rng.int(1, 1000), rng.int(LIMIT - 1000, LIMIT)])
    return {"queries": queries}


def short_queries(rng):
    # A pool of short ranges, sampled with repeats.
    pool = []
    for _ in range(300):
        low = rng.int(1, LIMIT - 40)
        pool.append([low, low + rng.int(1, 40)])
    return {"queries": [pool[rng.int(0, len(pool) - 1)] for _ in range(COUNT)]}
