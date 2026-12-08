"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def dense_cities(rng):
    # Every pair of cities has a road, with random lengths.
    edges = [[a, b, rng.int(1, 10000)] for a in range(N) for b in range(a + 1, N)]
    return {"n": N, "edges": edges, "distance_threshold": rng.int(1, 10000)}


def sparse_cities(rng):
    # About 300 roads between random pairs of cities.
    pairs = set()
    while len(pairs) < 300:
        a = rng.int(0, N - 2)
        b = rng.int(a + 1, N - 1)
        pairs.add((a, b))
    edges = [[a, b, rng.int(1, 10000)] for a, b in sorted(pairs)]
    return {"n": N, "edges": edges, "distance_threshold": rng.int(1, 10000)}


def chain_cities(rng):
    # A single line of 100 cities, so the shortest trips run the whole length.
    edges = [[i, i + 1, rng.int(1, 10000)] for i in range(N - 1)]
    return {"n": N, "edges": edges, "distance_threshold": rng.int(1, 10000)}
