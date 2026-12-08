"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 10**15


def random_spread(rng):
    queries = []
    for _ in range(500):
        lo = rng.int(0, LIMIT)
        queries.append([lo, rng.int(lo, LIMIT), rng.int(1, 10**5)])
    return {"queries": queries}


def near_limit(rng):
    queries = []
    for _ in range(500):
        lo = rng.int(LIMIT - 10**12, LIMIT)
        queries.append([lo, rng.int(lo, LIMIT), rng.int(1, 10**5)])
    return {"queries": queries}


def short_windows(rng):
    queries = []
    for _ in range(500):
        lo = rng.int(0, LIMIT - 60)
        queries.append([lo, lo + rng.int(0, 60), rng.int(1, 10**5)])
    return {"queries": queries}
