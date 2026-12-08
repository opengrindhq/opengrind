"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 300
M = 2000


def random_graph(rng):
    # A random spanning tree first, so the graph is connected, then random extra edges.
    edges = []
    for v in range(1, N):
        edges.append([rng.int(0, v - 1), v, rng.int(0, 10000)])
    while len(edges) < M:
        u = rng.int(0, N - 1)
        v = rng.int(0, N - 1)
        if u != v:
            edges.append([u, v, rng.int(0, 10000)])
    rng.shuffle(edges)
    return {"n": N, "edges": edges}


def equal_weights(rng):
    # A long path plus extra edges, every weight 7: every spanning tree costs the same.
    edges = [[i, i + 1, 7] for i in range(N - 1)]
    while len(edges) < M:
        u = rng.int(0, N - 1)
        v = rng.int(0, N - 1)
        if u != v:
            edges.append([u, v, 7])
    rng.shuffle(edges)
    return {"n": N, "edges": edges}


def heavy_path(rng):
    # A path of maximum-weight edges, with extra edges of random weight.
    edges = [[i, i + 1, 10000] for i in range(N - 1)]
    while len(edges) < M:
        u = rng.int(0, N - 1)
        v = rng.int(0, N - 1)
        if u != v:
            edges.append([u, v, rng.int(0, 10000)])
    rng.shuffle(edges)
    return {"n": N, "edges": edges}
