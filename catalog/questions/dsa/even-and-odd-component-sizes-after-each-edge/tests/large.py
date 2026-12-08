# Generators for the large tests. Each takes the harness rng and returns the arguments by name.

N = 100_000


def random_tree(rng):
    n = N
    perm = list(range(n))
    rng.shuffle(perm)
    edges = []
    for i in range(1, n):
        p = rng.int(0, i - 1)
        edges.append([perm[i], perm[p]])
    rng.shuffle(edges)
    return {'n': n, 'edges': edges}


def long_path(rng):
    n = N
    perm = list(range(n))
    rng.shuffle(perm)
    return {'n': n, 'edges': [[perm[i], perm[i + 1]] for i in range(n - 1)]}


def paired_blocks(rng):
    n = N
    perm = list(range(n))
    rng.shuffle(perm)
    edges = [[perm[i], perm[i + 1]] for i in range(0, n, 2)]
    edges += [[perm[0], perm[2 * k]] for k in range(1, n // 2)]
    return {'n': n, 'edges': edges}
