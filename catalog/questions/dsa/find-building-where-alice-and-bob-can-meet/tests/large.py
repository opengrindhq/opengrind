"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000
Q = 50_000
TOP = 1_000_000_000


def _queries(rng):
    return [[rng.int(0, N - 1), rng.int(0, N - 1)] for _ in range(Q)]


def random_case(rng):
    return {"heights": [rng.int(1, TOP) for _ in range(N)], "queries": _queries(rng)}


def falling_case(rng):
    # Strictly shorter buildings from left to right, so a building is never beaten by one further right.
    return {"heights": [TOP - i for i in range(N)], "queries": _queries(rng)}


def few_levels(rng):
    return {"heights": [rng.int(1, 20) for _ in range(N)], "queries": _queries(rng)}
