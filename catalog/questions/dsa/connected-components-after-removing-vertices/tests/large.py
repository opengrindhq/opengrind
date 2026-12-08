N = 100_000


def random_graph(rng):
    edges = []
    for _ in range(N):
        u = rng.int(0, N - 1)
        v = rng.int(0, N - 1)
        if u != v:
            edges.append([u, v])
    invaders = rng.sample(list(range(N)), 30_000)
    return {"n": N, "edges": edges, "invaders": invaders}


def long_path(rng):
    # One long chain with every seventh kingdom invaded: many small groups, deep walks.
    edges = [[i, i + 1] for i in range(N - 1)]
    invaders = list(range(0, N, 7))
    return {"n": N, "edges": edges, "invaders": invaders}


def mostly_invaded(rng):
    # Random roads, but only 500 kingdoms survive.
    edges = []
    for _ in range(N):
        u = rng.int(0, N - 1)
        v = rng.int(0, N - 1)
        if u != v:
            edges.append([u, v])
    keep = set(rng.sample(list(range(N)), 500))
    invaders = [v for v in range(N) if v not in keep]
    return {"n": N, "edges": edges, "invaders": invaders}
