# Generators for the large and random tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 5000


def random_tree(rng):
    edges = []
    for i in range(1, N):
        p = rng.int(0, i - 1)
        edges.append([p, i] if rng.int(0, 1) == 0 else [i, p])
    rng.shuffle(edges)
    return {'n': N, 'edges': edges}


def chain_row(rng):
    # A single path from the root: the deepest possible tree.
    return {'n': N, 'edges': [[i, i + 1] for i in range(N - 1)]}


def star_tree(rng):
    # The root holds every other node as a leaf.
    return {'n': N, 'edges': [[0, i] for i in range(1, N)]}


def small_random(rng):
    n = rng.int(3, 30)
    edges = []
    for i in range(1, n):
        p = rng.int(0, i - 1)
        edges.append([p, i] if rng.int(0, 1) == 0 else [i, p])
    rng.shuffle(edges)
    return {'n': n, 'edges': edges}
