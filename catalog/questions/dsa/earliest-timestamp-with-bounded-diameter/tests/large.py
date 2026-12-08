N = 100


def random_dense(rng):
    edges = []
    for _ in range(2000):
        a = rng.int(0, 99)
        b = rng.int(0, 98)
        if b >= a:
            b += 1
        edges.append([rng.int(0, 1000000000), a, b])
    return {"n": 100, "edges": edges, "k": 2}


def random_sparse(rng):
    edges = []
    for _ in range(2000):
        a = rng.int(0, 99)
        b = rng.int(0, 98)
        if b >= a:
            b += 1
        edges.append([rng.int(0, 50), a, b])
    return {"n": 100, "edges": edges, "k": 4}


def path_chain(rng):
    edges = [[rng.int(0, 1000000000), i, i + 1] for i in range(99)]
    for _ in range(1901):
        a = rng.int(0, 99)
        b = rng.int(0, 98)
        if b >= a:
            b += 1
        edges.append([rng.int(0, 1000000000), a, b])
    rng.shuffle(edges)
    return {"n": 100, "edges": edges, "k": 3}
