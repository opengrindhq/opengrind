"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 5_000
EDGES = 60_000


def big_ring(rng):
    # Every vertex reaches every other one round one loop: a single component, reached 5,000 steps deep.
    return {"n": N, "edges": [[i, (i + 1) % N] for i in range(N)]}


def random_dag(rng):
    # Every edge runs from a smaller vertex to a larger one, so there are no loops at all.
    edges = []
    while len(edges) < EDGES:
        a = rng.int(0, N - 1)
        b = rng.int(0, N - 1)
        if a != b:
            edges.append([min(a, b), max(a, b)])
    return {"n": N, "edges": edges}


def random_digraph(rng):
    # Random edges in both directions: most vertices end up in one large component.
    edges = []
    while len(edges) < EDGES:
        a = rng.int(0, N - 1)
        b = rng.int(0, N - 1)
        if a != b:
            edges.append([a, b])
    return {"n": N, "edges": edges}


def two_rings(rng):
    # Two loops of 2,500 vertices joined by one edge that goes one way only.
    half = N // 2
    edges = [[i, (i + 1) % half] for i in range(half)]
    edges += [[half + i, half + (i + 1) % half] for i in range(half)]
    edges.append([half - 1, half])
    return {"n": N, "edges": edges}
