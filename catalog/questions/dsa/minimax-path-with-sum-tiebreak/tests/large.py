N = 100_000


def random_graph(rng):
    order = list(range(N))
    rng.shuffle(order)
    edges = []
    for i in range(N - 1):
        edges.append([order[i], order[i + 1], rng.int(0, 10_000)])
    for _ in range(100_000):
        u = rng.int(0, N - 1)
        v = (u + rng.int(1, N - 1)) % N
        edges.append([u, v, rng.int(0, 10_000)])
    return {'n': N, 'edges': edges, 'source': order[0], 'destination': order[-1]}


def deep_chain(rng):
    # A long chain of random weights. One chain edge is at the limit, and a direct edge
    # of the same weight joins the two ends, so the short route wins the tiebreak.
    edges = [[i, i + 1, rng.int(0, 10_000)] for i in range(N - 1)]
    edges[N // 2][2] = 10_000
    edges.append([0, N - 1, 10_000])
    return {'n': N, 'edges': edges, 'source': 0, 'destination': N - 1}


def wide_star(rng):
    edges = [[0, i, rng.int(0, 10_000)] for i in range(1, N)]
    return {'n': N, 'edges': edges, 'source': 1, 'destination': 2}
