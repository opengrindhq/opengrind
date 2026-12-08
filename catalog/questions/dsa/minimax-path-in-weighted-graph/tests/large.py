# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.
N = 100_000


def large_random(rng):
    edges = []
    for _ in range(150_000):
        a = rng.int(0, N - 1)
        b = rng.int(0, N - 1)
        edges.append([a, b, rng.int(0, 1_000_000_000)])
    return {'n': N, 'edges': edges, 'source': 0, 'target': N - 1}


def large_chain(rng):
    # A long path with weights rising along it, listed in shuffled order.
    edges = [[i, i + 1, i * 10 + 1] for i in range(N - 1)]
    rng.shuffle(edges)
    return {'n': N, 'edges': edges, 'source': 0, 'target': N - 1}


def large_no_path(rng):
    # Vertices from half the row upward never get an edge, so the target is cut off.
    half = N // 2
    edges = []
    for _ in range(100_000):
        a = rng.int(0, half - 1)
        b = rng.int(0, half - 1)
        edges.append([a, b, rng.int(0, 1_000_000_000)])
    return {'n': N, 'edges': edges, 'source': 0, 'target': N - 1}
