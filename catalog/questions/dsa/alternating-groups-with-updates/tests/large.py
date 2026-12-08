"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 50000


def random_mix(rng):
    # Random colours, half the queries are counts and half are changes.
    n = LIMIT
    colors = [rng.int(0, 1) for _ in range(n)]
    queries = []
    for _ in range(LIMIT):
        if rng.int(0, 1) == 0:
            queries.append([1, rng.int(3, n - 1)])
        else:
            queries.append([2, rng.int(0, n - 1), rng.int(0, 1)])
    return {"colors": colors, "queries": queries}


def alternating_updates(rng):
    # Starts fully alternating, so every change breaks or joins many stretches; counts ask for short groups.
    n = rng.int(40000, LIMIT)
    colors = [i % 2 for i in range(n)]
    queries = []
    for _ in range(LIMIT):
        if rng.int(0, 2) == 0:
            queries.append([1, rng.int(3, 20)])
        else:
            queries.append([2, rng.int(0, n - 1), rng.int(0, 1)])
    return {"colors": colors, "queries": queries}


def wide_sizes(rng):
    # Long groups, up to one tile short of the whole ring.
    n = rng.int(45000, LIMIT)
    colors = [rng.int(0, 1) for _ in range(n)]
    queries = []
    for _ in range(LIMIT):
        queries.append([1, rng.int(n - 5, n - 1)])
    return {"colors": colors, "queries": queries}
