"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_big(rng):
    n = 100
    edges = []
    for u in range(1, n + 1):
        for v in range(u + 1, n + 1):
            w = rng.int(1, 1000000)
            if rng.int(0, 1) == 1:
                edges.append([u, v, w])
            else:
                edges.append([v, u, w])
    rng.shuffle(edges)
    queries = [[rng.int(1, n), rng.int(1, n)] for _ in range(100000)]
    return {"vertices": n, "edges": edges, "queries": queries}


def chain_big(rng):
    # A path through every vertex with heavy edges, so the longest distances are near 10^8.
    n = 100
    edges = [[i, i + 1, rng.int(900000, 1000000)] for i in range(1, n)]
    rng.shuffle(edges)
    queries = [[rng.int(1, n), rng.int(1, n)] for _ in range(100000)]
    return {"vertices": n, "edges": edges, "queries": queries}


def split_big(rng):
    # Two halves with no edge between them, so random queries often have no path.
    n = 100
    edges = []
    for lo, hi in ((1, 50), (51, 100)):
        for u in range(lo, hi):
            edges.append([u, u + 1, rng.int(1, 1000000)])
        for _ in range(60):
            a = rng.int(lo, hi - 1)
            b = rng.int(a + 1, hi)
            edges.append([a, b, rng.int(1, 1000000)])
    rng.shuffle(edges)
    queries = [[rng.int(1, n), rng.int(1, n)] for _ in range(100000)]
    return {"vertices": n, "edges": edges, "queries": queries}
