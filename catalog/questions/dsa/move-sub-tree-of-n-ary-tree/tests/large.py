# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100000


def random_tree(rng):
    labels = list(range(N))
    rng.shuffle(labels)
    parent = [-1] * N
    for i in range(1, N):
        parent[labels[i]] = labels[rng.int(0, i - 1)]
    p = rng.int(0, N - 1)
    q = (p + rng.int(1, N - 1)) % N
    return {'parent': parent, 'p': p, 'q': q}


def deep_chain(rng):
    # One long branch: each node hangs under the one before it.
    parent = [-1] + [i - 1 for i in range(1, N)]
    return {'parent': parent, 'p': 0, 'q': N - 1}


def deep_inside(rng):
    # Same chain, with p near the top and q far below it, so q is always inside p's subtree.
    parent = [-1] + [i - 1 for i in range(1, N)]
    p = rng.int(1, 1000)
    q = rng.int(50000, N - 1)
    return {'parent': parent, 'p': p, 'q': q}
