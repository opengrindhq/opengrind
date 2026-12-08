"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 20_000


def layered_overflow(rng):
    # Thirty layers of two nodes, each joined to both nodes of the next layer. Every walk picks one node per
    # layer, so there are 2 to the 30th restricted paths, more than the modulus.
    layers = 30
    last = 2 * layers + 2
    edges = [[1, 2, 1], [1, 3, 1]]
    for k in range(1, layers):
        for a in (2 * k, 2 * k + 1):
            for b in (2 * k + 2, 2 * k + 3):
                edges.append([a, b, 1])
    for a in (2 * layers, 2 * layers + 1):
        edges.append([a, last, 1])
    return {"n": last, "edges": edges}


def long_chain(rng):
    # A single path through every node, so the only restricted path runs its whole length.
    return {"n": N, "edges": [[i, i + 1, rng.int(1, 100_000)] for i in range(1, N)]}


def random_graph(rng):
    edges, used = [], set()
    for v in range(2, N + 1):
        u = rng.int(1, v - 1)
        used.add((u, v))
        edges.append([u, v, rng.int(1, 100_000)])
    while len(edges) < 40_000:
        u = rng.int(1, N)
        v = rng.int(1, N)
        a, b = min(u, v), max(u, v)
        if a == b or (a, b) in used:
            continue
        used.add((a, b))
        edges.append([u, v, rng.int(1, 100_000)])
    rng.shuffle(edges)
    return {"n": N, "edges": edges}


def heavy_graph(rng):
    # The same shape as random_graph, but every edge has the largest weight.
    edges, used = [], set()
    for v in range(2, N + 1):
        u = rng.int(1, v - 1)
        used.add((u, v))
        edges.append([u, v, 100_000])
    while len(edges) < 40_000:
        u = rng.int(1, N)
        v = rng.int(1, N)
        a, b = min(u, v), max(u, v)
        if a == b or (a, b) in used:
            continue
        used.add((a, b))
        edges.append([u, v, 100_000])
    rng.shuffle(edges)
    return {"n": N, "edges": edges}
