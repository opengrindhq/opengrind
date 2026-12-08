"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
MAX_DISTANCE = 1_000_000_000


def _other(rng, node):
    other = rng.int(0, N - 1)
    while other == node:
        other = rng.int(0, N - 1)
    return other


def random_graph(rng):
    edges = []
    for _ in range(N):
        u = rng.int(0, N - 1)
        edges.append([u, _other(rng, u), rng.int(1, MAX_DISTANCE)])
    queries = []
    for _ in range(N):
        p = rng.int(0, N - 1)
        queries.append([p, _other(rng, p), rng.int(1, MAX_DISTANCE)])
    return {"n": N, "edge_list": edges, "queries": queries}


def chain_graph(rng):
    edges = [[i, i + 1, rng.int(1, MAX_DISTANCE)] for i in range(N - 1)]
    queries = []
    for _ in range(N):
        p = rng.int(0, N - 1)
        queries.append([p, _other(rng, p), rng.int(1, MAX_DISTANCE)])
    return {"n": N, "edge_list": edges, "queries": queries}
