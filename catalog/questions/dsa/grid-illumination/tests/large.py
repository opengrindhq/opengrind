"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

BIG = 1_000_000_000


def sparse_grid(rng):
    lamps = [[rng.int(0, BIG - 1), rng.int(0, BIG - 1)] for _ in range(20000)]
    queries = []
    for _ in range(20000):
        if rng.int(0, 1) == 0:
            # A random cell on a billion-cell grid is almost never lit.
            queries.append([rng.int(0, BIG - 1), rng.int(0, BIG - 1)])
        else:
            # Sharing a row or a column with a lamp: lit, unless that lamp was switched off already.
            r, c = lamps[rng.int(0, 19999)]
            if rng.int(0, 1) == 0:
                queries.append([r, rng.int(0, BIG - 1)])
            else:
                queries.append([rng.int(0, BIG - 1), c])
    return {"n": BIG, "lamps": lamps, "queries": queries}


def medium_grid(rng):
    # Lamps and queries on a 100,000 by 100,000 grid: about half the queries are lit, and the switch-offs matter.
    n = 100000
    lamps = [[rng.int(0, n - 1), rng.int(0, n - 1)] for _ in range(20000)]
    queries = [[rng.int(0, n - 1), rng.int(0, n - 1)] for _ in range(20000)]
    return {"n": n, "lamps": lamps, "queries": queries}


def diagonal_line(rng):
    start = rng.int(0, 1000)
    lamps = [[start + i, start + i] for i in range(20000)]
    queries = []
    for _ in range(20000):
        x = start + rng.int(0, 19999)
        queries.append([x, x + rng.int(-1, 1)])
    return {"n": BIG, "lamps": lamps, "queries": queries}
