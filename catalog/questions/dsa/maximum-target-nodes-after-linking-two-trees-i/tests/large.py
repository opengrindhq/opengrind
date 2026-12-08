"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

SIZE = 1000


def _random_tree(rng, size):
    # Each new node hangs off a random earlier node, so the tree is random but always connected.
    return [[rng.int(0, v - 1), v] for v in range(1, size)]


def random_trees(rng):
    return {"edges1": _random_tree(rng, SIZE), "edges2": _random_tree(rng, SIZE), "k": rng.int(2, 30)}


def long_paths(rng):
    # Two straight paths: the deepest trees the limits allow, with a middle-sized k.
    return {"edges1": [[v - 1, v] for v in range(1, SIZE)], "edges2": [[v - 1, v] for v in range(1, SIZE)], "k": 500}


def star_and_tree(rng):
    # A star in the first tree: one hub, so many nodes share the same short distances.
    return {"edges1": [[0, v] for v in range(1, SIZE)], "edges2": _random_tree(rng, SIZE), "k": 2}
