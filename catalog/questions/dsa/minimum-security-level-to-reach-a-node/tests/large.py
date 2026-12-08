N = 100_000


def random_graph(rng):
    edges = []
    for _ in range(50_000):
        a = rng.int(0, N - 1)
        b = rng.int(0, N - 1)
        edges.append([a, b, rng.int(0, 1_000_000_000)])
    u = rng.int(0, N - 1)
    v = (u + rng.int(1, N - 1)) % N
    return {"n": N, "edges": edges, "u": u, "v": v}


def long_chain(rng):
    # A single one-way path of 50,000 edges with rising levels, shuffled so the order in the list is not the path.
    edges = [[i, i + 1, i * 20_000] for i in range(50_000)]
    rng.shuffle(edges)
    return {"n": N, "edges": edges, "u": 0, "v": 50_000}


def full_ring(rng):
    # A directed ring where every edge sits at the level limit, so the answer is the largest possible.
    n = 50_000
    edges = [[i, (i + 1) % n, 1_000_000_000] for i in range(n)]
    return {"n": n, "edges": edges, "u": 0, "v": 25_000}
