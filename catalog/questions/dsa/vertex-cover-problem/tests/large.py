def random_dense(rng):
    n = 24
    seen = set()
    edges = []
    while len(edges) < 60:
        a = rng.int(1, n)
        b = rng.int(1, n)
        if a == b:
            continue
        key = (min(a, b), max(a, b))
        if key in seen:
            continue
        seen.add(key)
        edges.append([a, b])
    return {"n": n, "edges": edges}


def random_sparse(rng):
    n = 24
    seen = set()
    edges = []
    while len(edges) < 18:
        a = rng.int(1, n)
        b = rng.int(1, n)
        if a == b:
            continue
        key = (min(a, b), max(a, b))
        if key in seen:
            continue
        seen.add(key)
        edges.append([a, b])
    return {"n": n, "edges": edges}


def big_cycle(rng):
    n = 24
    order = list(range(1, n + 1))
    rng.shuffle(order)
    edges = []
    for i in range(n):
        edges.append([order[i], order[(i + 1) % n]])
    return {"n": n, "edges": edges}
