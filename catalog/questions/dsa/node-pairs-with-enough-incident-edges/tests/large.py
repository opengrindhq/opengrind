"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

JUNCTIONS = 20_000
ROADS = 100_000


def _road(rng, n):
    # A road between two different junctions, drawn uniformly enough for a random layout.
    u = rng.int(1, n)
    v = rng.int(1, n - 1)
    return [u, v + 1 if v >= u else v]


def random_roads(rng):
    edges = [_road(rng, JUNCTIONS) for _ in range(ROADS)]
    queries = [rng.int(0, ROADS - 1) for _ in range(20)]
    return {"n": JUNCTIONS, "edges": edges, "queries": queries}


def hub_roads(rng):
    # Every road touches junction 1, so its load is high and many pairs share the same hub.
    edges = [[1, rng.int(2, JUNCTIONS)] for _ in range(ROADS)]
    queries = [rng.int(0, ROADS - 1) for _ in range(20)]
    return {"n": JUNCTIONS, "edges": edges, "queries": queries}


def bundle_roads(rng):
    # One hundred thousand parallel roads between two junctions: the largest loads the limits allow.
    edges = [[7, 8] for _ in range(ROADS)]
    queries = [0, 1, ROADS - 1] + [rng.int(0, ROADS - 1) for _ in range(17)]
    return {"n": JUNCTIONS, "edges": edges, "queries": queries}
