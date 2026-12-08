N = 1000


def random_connected(rng):
    roads = []
    seen = set()
    for i in range(1, N):
        p = rng.int(0, i - 1)
        roads.append([p, i, rng.int(1, 1000)])
        seen.add((p, i))
    while len(roads) < 1000:
        a = rng.int(0, N - 1)
        b = rng.int(0, N - 1)
        if a == b:
            continue
        key = (min(a, b), max(a, b))
        if key in seen:
            continue
        seen.add(key)
        roads.append([a, b, rng.int(1, 1000)])
    rng.shuffle(roads)
    return {'n': N, 'roads': roads}


def tree_only(rng):
    roads = []
    for i in range(1, N):
        roads.append([rng.int(0, i - 1), i, rng.int(1, 1000)])
    rng.shuffle(roads)
    return {'n': N, 'roads': roads}


def long_ring(rng):
    roads = []
    for i in range(N):
        roads.append([i, (i + 1) % N, rng.int(1, 1000)])
    rng.shuffle(roads)
    return {'n': N, 'roads': roads}
