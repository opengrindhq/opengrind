"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

Q = 100_000


def random_queries(rng):
    queries = []
    for _ in range(Q):
        a = rng.int(1, 1_000_000)
        b = rng.int(a, 1_000_000)
        k = rng.int(1, 1_000)
        queries.append([a, b, k])
    return {"queries": queries}


def full_range_queries(rng):
    # Every query spans the whole table; K is spread so many answers exist and some do not.
    return {"queries": [[1, 1_000_000, rng.int(1, 80_000)] for _ in range(Q)]}


def tight_ranges(rng):
    # Short windows (at most 101 numbers wide) anywhere in the table, with small K.
    queries = []
    for _ in range(Q):
        a = rng.int(1, 999_900)
        b = a + rng.int(0, 100)
        k = rng.int(1, 8)
        queries.append([a, b, k])
    return {"queries": queries}
