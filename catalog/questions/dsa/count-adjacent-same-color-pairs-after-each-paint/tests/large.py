"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_queries(rng):
    return {"n": N, "queries": [[rng.int(0, N - 1), rng.int(1, 100_000)] for _ in range(N)]}


def paint_all(rng):
    # Every cell is painted once, in order, with the largest color: the count rises by one per paint.
    return {"n": N, "queries": [[i, 100_000] for i in range(N)]}


def few_colors(rng):
    # Only two colors, so pairs keep forming and breaking.
    return {"n": N, "queries": [[rng.int(0, N - 1), rng.int(1, 2)] for _ in range(N)]}
