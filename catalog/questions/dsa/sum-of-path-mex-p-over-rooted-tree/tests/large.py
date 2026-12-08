"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_tree(rng):
    n = N
    perm = list(range(n))
    rng.shuffle(perm)
    parent = [0] * n
    values = [0] * n
    for i in range(n):
        parent[perm[i]] = -1 if i == 0 else perm[rng.int(0, i - 1)]
        values[perm[i]] = rng.int(1, 10)
    return {"parent": parent, "values": values}


def deep_path(rng):
    n = N
    perm = list(range(n))
    rng.shuffle(perm)
    parent = [0] * n
    values = [0] * n
    for i in range(n):
        parent[perm[i]] = -1 if i == 0 else perm[i - 1]
        values[perm[i]] = rng.int(1, 10)
    return {"parent": parent, "values": values}


def star_tree(rng):
    n = N
    perm = list(range(n))
    rng.shuffle(perm)
    parent = [0] * n
    values = [0] * n
    for i in range(n):
        parent[perm[i]] = -1 if i == 0 else perm[0]
        values[perm[i]] = rng.int(1, 10)
    return {"parent": parent, "values": values}
