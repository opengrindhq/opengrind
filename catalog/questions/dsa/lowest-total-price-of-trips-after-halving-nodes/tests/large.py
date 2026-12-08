"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50
TRIPS = 100


def long_random_tree(rng):
    # Each node hangs off a random earlier node, so the tree is random and valid.
    edges = [[i, rng.int(0, i - 1)] for i in range(1, N)]
    price = [2 * rng.int(1, 500) for _ in range(N)]
    trips = [[rng.int(0, N - 1), rng.int(0, N - 1)] for _ in range(TRIPS)]
    return {"n": N, "edges": edges, "price": price, "trips": trips}


def long_chain(rng):
    # A single path of 50 nodes: the deepest tree the limits allow.
    edges = [[i, i + 1] for i in range(N - 1)]
    price = [2 * rng.int(1, 500) for _ in range(N)]
    trips = [[rng.int(0, N - 1), rng.int(0, N - 1)] for _ in range(TRIPS)]
    return {"n": N, "edges": edges, "price": price, "trips": trips}


def long_star_maximum(rng):
    # One hub joined to 49 leaves, every price at the upper limit.
    edges = [[0, i] for i in range(1, N)]
    price = [1000] * N
    trips = [[rng.int(0, N - 1), rng.int(0, N - 1)] for _ in range(TRIPS)]
    return {"n": N, "edges": edges, "price": price, "trips": trips}
