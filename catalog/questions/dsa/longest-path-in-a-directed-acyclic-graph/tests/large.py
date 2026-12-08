"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_dag(rng):
    # Random order of the vertices; every edge points forward in that order, so the graph is acyclic.
    order = list(range(N))
    rng.shuffle(order)
    edges = []
    for _ in range(3000):
        i = rng.int(0, N - 2)
        j = rng.int(i + 1, N - 1)
        edges.append([order[i], order[j]])
    return {'vertices': N, 'edges': edges, 'source': order[rng.int(0, 99)]}


def long_chain(rng):
    # A single chain through every vertex, plus forward shortcuts: the answer is N - 1.
    order = list(range(N))
    rng.shuffle(order)
    edges = [[order[i], order[i + 1]] for i in range(N - 1)]
    for _ in range(3000 - len(edges)):
        i = rng.int(0, N - 2)
        j = rng.int(i + 1, N - 1)
        edges.append([order[i], order[j]])
    return {'vertices': N, 'edges': edges, 'source': order[0]}


def fan_out(rng):
    # The source points at every other vertex, and more forward edges link the rest.
    edges = [[0, v] for v in range(1, N)]
    for _ in range(3000 - len(edges)):
        a = rng.int(1, N - 2)
        b = rng.int(a + 1, N - 1)
        edges.append([a, b])
    return {'vertices': N, 'edges': edges, 'source': 0}
