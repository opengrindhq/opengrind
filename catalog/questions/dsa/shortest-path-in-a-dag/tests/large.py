"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000
M = 50_000


def random_dag(rng):
    # Vertices get a random order; every edge points forward in that order, so there are no cycles.
    order = list(range(N))
    rng.shuffle(order)
    edges = []
    while len(edges) < M:
        i = rng.int(0, N - 2)
        j = rng.int(i + 1, N - 1)
        edges.append([order[i], order[j], rng.int(1, 10_000)])
    return {"n": N, "edges": edges}


def long_chain(rng):
    # One chain from vertex 0 through every vertex, its edges listed in shuffled order: 50,000 steps deep.
    rest = list(range(1, N))
    rng.shuffle(rest)
    order = [0] + rest
    edges = [[order[i], order[i + 1], rng.int(1, 10_000)] for i in range(N - 1)]
    rng.shuffle(edges)
    return {"n": N, "edges": edges}
