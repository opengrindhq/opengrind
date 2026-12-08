N = 10000


def deep_chain(rng):
    edges = [[i, i + 1] for i in range(1, N)]
    rng.shuffle(edges)
    return {'n': N, 'edges': edges}


def big_cycle(rng):
    edges = [[i, i + 1] for i in range(1, N)]
    edges.append([N, 1])
    rng.shuffle(edges)
    return {'n': N, 'edges': edges}


def random_graph(rng):
    edges = []
    seen = set()
    for i in range(2, N + 1):
        p = rng.int(1, i - 1)
        edges.append([p, i])
        seen.add((p, i))
    while len(edges) < N:
        u = rng.int(1, N)
        v = rng.int(1, N)
        if u == v:
            continue
        key = (min(u, v), max(u, v))
        if key in seen:
            continue
        seen.add(key)
        edges.append([u, v])
    rng.shuffle(edges)
    return {'n': N, 'edges': edges}
