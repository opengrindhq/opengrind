"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def burst_at_one(rng):
    # Everyone orders at once and every dish takes the longest time. The total wait passes 32 bits.
    return {"customers": [[1, 10_000] for _ in range(N)]}


def random_arrivals(rng):
    # Orders spread evenly over the whole range, with random dish times.
    return {"customers": [[i * 10_000 // N + 1, rng.int(1, 10_000)] for i in range(N)]}


def big_backlog(rng):
    # Orders all come in during the first hundred minutes, so the cook falls far behind.
    return {"customers": [[i * 100 // N + 1, rng.int(1, 10_000)] for i in range(N)]}
