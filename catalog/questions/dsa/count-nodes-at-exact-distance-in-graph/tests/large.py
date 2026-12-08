"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 3000


def big_random(rng):
    edges = []
    for _ in range(10000):
        u = rng.int(1, N)
        v = rng.int(1, N)
        if v == u:
            v = u % N + 1
        edges.append([u, v])
    queries = [[rng.int(1, N), rng.int(0, 12)] for _ in range(100)]
    return {'n': N, 'edges': edges, 'queries': queries}


def long_path(rng):
    # A single chain of 3000 nodes, so the far nodes are very far from the start.
    edges = [[i, i + 1] for i in range(1, N)]
    rng.shuffle(edges)
    queries = [[rng.int(1, N), rng.int(0, N)] for _ in range(100)]
    return {'n': N, 'edges': edges, 'queries': queries}


def dense_small(rng):
    n = 150
    edges = []
    for _ in range(10000):
        u = rng.int(1, n)
        v = rng.int(1, n)
        if v == u:
            v = u % n + 1
        edges.append([u, v])
    queries = [[rng.int(1, n), rng.int(0, 4)] for _ in range(100)]
    return {'n': n, 'edges': edges, 'queries': queries}
