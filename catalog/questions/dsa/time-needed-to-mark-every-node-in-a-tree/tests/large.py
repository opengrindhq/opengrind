"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_tree(rng):
    # Each node after the first hangs off a random earlier node.
    return {"edges": [[i, rng.int(0, i - 1)] for i in range(1, N)]}


def long_path(rng):
    # One path through every node in order: the deepest tree there can be.
    return {"edges": [[i, i + 1] for i in range(N - 1)]}


def big_star(rng):
    # Every node hangs off node 0.
    return {"edges": [[0, i] for i in range(1, N)]}
