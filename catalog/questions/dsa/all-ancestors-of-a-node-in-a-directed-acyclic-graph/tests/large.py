"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_dag(rng):
    # A random order of the nodes; each link goes forward in that order, so there are no cycles.
    n = 1000
    order = list(range(n))
    rng.shuffle(order)
    pairs = set()
    while len(pairs) < 2000:
        i = rng.int(0, n - 2)
        j = rng.int(i + 1, n - 1)
        pairs.add((i, j))
    edges = [[order[i], order[j]] for i, j in sorted(pairs)]
    rng.shuffle(edges)
    return {"n": n, "edges": edges}


def shuffled_chain(rng):
    # One path through all 1000 nodes, in a random order of their numbers.
    n = 1000
    order = list(range(n))
    rng.shuffle(order)
    edges = [[order[i], order[i + 1]] for i in range(n - 1)]
    rng.shuffle(edges)
    return {"n": n, "edges": edges}


def dense_dag(rng):
    # Every node links forward to every later node in the order: the most links 63 nodes can have.
    n = 63
    order = list(range(n))
    rng.shuffle(order)
    edges = [[order[i], order[j]] for i in range(n) for j in range(i + 1, n)]
    rng.shuffle(edges)
    return {"n": n, "edges": edges}
