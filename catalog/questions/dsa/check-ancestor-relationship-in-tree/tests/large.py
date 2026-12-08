"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000
Q = 100_000


def _labels(rng):
    perm = list(range(N))
    rng.shuffle(perm)
    return perm


def _queries(rng, parent):
    xs = [rng.int(0, N - 1) for _ in range(Q)]
    ys = [rng.int(0, N - 1) for _ in range(Q)]
    return {"parent": parent, "xs": xs, "ys": ys}


def random_tree(rng):
    # Each node attaches to a random earlier node, so the depth stays modest.
    perm = _labels(rng)
    parent = [-1] * N
    for i in range(1, N):
        parent[perm[i]] = perm[rng.int(0, i - 1)]
    return _queries(rng, parent)


def chain_tree(rng):
    # One long path from the root: the depth is N - 1.
    perm = _labels(rng)
    parent = [-1] * N
    for i in range(1, N):
        parent[perm[i]] = perm[i - 1]
    return _queries(rng, parent)


def bushy_tree(rng):
    # A full binary tree: every node has at most two children.
    perm = _labels(rng)
    parent = [-1] * N
    for i in range(1, N):
        parent[perm[i]] = perm[(i - 1) // 2]
    return _queries(rng, parent)
