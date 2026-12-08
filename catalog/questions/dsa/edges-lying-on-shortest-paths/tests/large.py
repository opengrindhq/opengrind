"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_graph(rng):
    # A random tree on 20,000 nodes, then random extra edges up to 50,000 in all. Connected.
    n = 20000
    m = 50000
    edges = []
    seen = set()
    for i in range(1, n):
        parent = rng.int(0, i - 1)
        seen.add((parent, i))
        edges.append([parent, i, rng.int(1, 100000)])
    while len(edges) < m:
        a = rng.int(0, n - 1)
        b = rng.int(0, n - 1)
        if a == b:
            continue
        pair = (min(a, b), max(a, b))
        if pair in seen:
            continue
        seen.add(pair)
        edges.append([a, b, rng.int(1, 100000)])
    rng.shuffle(edges)
    return {"n": n, "edges": edges}


def dense_small_weights(rng):
    # 500 nodes and 50,000 edges with weights of 1 or 2, so many routes tie.
    n = 500
    m = 50000
    edges = []
    seen = set()
    while len(edges) < m:
        a = rng.int(0, n - 1)
        b = rng.int(0, n - 1)
        if a == b:
            continue
        pair = (min(a, b), max(a, b))
        if pair in seen:
            continue
        seen.add(pair)
        edges.append([a, b, rng.int(1, 2)])
    rng.shuffle(edges)
    return {"n": n, "edges": edges}
