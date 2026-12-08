"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_graph(rng):
    # Every node has an edge to a lower-numbered node, so each one reaches node 0; one extra edge is added at random.
    n = 100000
    edges = []
    for v in range(1, n):
        edges.append([v, rng.int(0, v - 1), rng.int(1, 1000000)])
    a = rng.int(1, n - 1)
    b = rng.int(0, n - 1)
    while b == a:
        b = rng.int(0, n - 1)
    edges.append([a, b, rng.int(1, 1000000)])
    return {"n": n, "edges": edges, "threshold": rng.int(1, 3)}


def long_chain(rng):
    # Node v leads only to node v - 1, so the walk down to node 0 is 99,999 edges long.
    n = 100000
    edges = [[v, v - 1, rng.int(1, 1000000)] for v in range(1, n)]
    return {"n": n, "edges": edges, "threshold": 1}


def star_to_zero(rng):
    # Every other node has one edge straight to node 0.
    n = 100000
    edges = [[v, 0, rng.int(1, 1000000)] for v in range(1, n)]
    return {"n": n, "edges": edges, "threshold": rng.int(1, 2)}
