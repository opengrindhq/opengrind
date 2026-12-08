"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_tree(rng):
    # Every node after the root hangs under a random earlier node, so the shape is random; the pairs are shuffled.
    edges = [[rng.int(0, i - 1), i] for i in range(1, N)]
    rng.shuffle(edges)
    return {"edges": edges}


def straight_path(rng):
    # One chain of 100,000 nodes: the deepest tree the limits allow.
    return {"edges": [[i, i + 1] for i in range(N - 1)]}


def heap_shaped(rng):
    # Node i hangs under (i - 1) // 2, so every level is full: the most balanced tree of this size.
    return {"edges": [[(i - 1) // 2, i] for i in range(1, N)]}
