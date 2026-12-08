"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_graph(rng):
    n = 100
    values = [rng.int(-10000, 10000) for _ in range(n)]
    edges = [[rng.int(0, n - 1), rng.int(0, n - 1)] for _ in range(1000)]
    return {"values": values, "edges": edges, "k": 1000}


def ring_chords(rng):
    # A ring through every node, then random extra edges to fill up to 1000.
    n = 100
    values = [rng.int(-10000, 10000) for _ in range(n)]
    edges = [[i, (i + 1) % n] for i in range(n)]
    while len(edges) < 1000:
        edges.append([rng.int(0, n - 1), rng.int(0, n - 1)])
    return {"values": values, "edges": edges, "k": 1000}


def all_max(rng):
    # Every node at the value limit and 1000 edges: the largest possible answer.
    n = 100
    edges = [[u, (u + d) % n] for d in range(1, 11) for u in range(n)]
    return {"values": [10000] * n, "edges": edges, "k": 1000}


def chain_row(rng):
    n = 30
    values = [rng.int(-10000, 10000) for _ in range(n)]
    edges = [[i, i + 1] for i in range(n - 1)]
    return {"values": values, "edges": edges, "k": 100}
