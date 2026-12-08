'''Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name. Expected outputs are computed by the build, never written here.'''


def dense_random(rng):
    edges = []
    for a in range(10):
        for b in range(a + 1, 10):
            edges.append([a, b, rng.int(1, 1000000)])
    rng.shuffle(edges)
    return {'n': 10, 'edges': edges, 's': rng.int(0, 9), 'k': rng.int(1, 1000000)}


def sparse_random(rng):
    pairs = []
    for a in range(10):
        for b in range(a + 1, 10):
            pairs.append((a, b))
    edges = []
    for a, b in rng.sample(pairs, 12):
        edges.append([a, b, rng.int(1, 1000)])
    return {'n': 10, 'edges': edges, 's': rng.int(0, 9), 'k': rng.int(1, 5000)}


def heavy_clique(rng):
    edges = []
    for a in range(10):
        for b in range(a + 1, 10):
            edges.append([a, b, 1000000])
    return {'n': 10, 'edges': edges, 's': rng.int(0, 9), 'k': 1000000}


def light_clique(rng):
    edges = []
    for a in range(10):
        for b in range(a + 1, 10):
            edges.append([a, b, 1])
    return {'n': 10, 'edges': edges, 's': rng.int(0, 9), 'k': 9}
