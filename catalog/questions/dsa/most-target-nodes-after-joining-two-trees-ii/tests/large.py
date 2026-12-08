"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_tree(rng, size):
    # A random tree on `size` nodes, with the labels shuffled so no node is special.
    labels = list(range(size))
    rng.shuffle(labels)
    return [[labels[rng.int(0, i - 1)], labels[i]] for i in range(1, size)]


def path(rng, size):
    # One straight path, the deepest tree of that size, with shuffled labels.
    labels = list(range(size))
    rng.shuffle(labels)
    return [[labels[i], labels[i + 1]] for i in range(size - 1)]


def two_random_trees(rng):
    return {"edges1": random_tree(rng, N), "edges2": random_tree(rng, N)}


def two_paths(rng):
    return {"edges1": path(rng, N), "edges2": path(rng, N)}


def star_and_random(rng):
    # One hub joined to every other node in the first tree, a random tree in the second.
    return {"edges1": [[0, i] for i in range(1, N)], "edges2": random_tree(rng, N)}
