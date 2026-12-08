# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100000


def random_paths(rng):
    # Shuffle the nodes, then cut them into chains of 1 to 6 nodes at random.
    order = list(range(N))
    rng.shuffle(order)
    edges = []
    i = 0
    while i < N:
        k = rng.int(1, 6)
        seg = order[i:i + k]
        for a, b in zip(seg, seg[1:]):
            edges.append([a, b, rng.int(0, 1000000000)])
        i += k
    return {'n': N, 'edges': edges}


def one_long_path(rng):
    # One chain through every node, in shuffled order, so the start is not node 0.
    order = list(range(N))
    rng.shuffle(order)
    edges = [[order[i], order[i + 1], rng.int(0, 1000000000)] for i in range(N - 1)]
    return {'n': N, 'edges': edges}


def full_pairs(rng):
    # Separate two-node chains, every weight at the limit.
    edges = [[2 * i, 2 * i + 1, 1000000000] for i in range(N // 2)]
    return {'n': N, 'edges': edges}
