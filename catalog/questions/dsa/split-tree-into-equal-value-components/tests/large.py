"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 20000


def _random_parents(rng):
    # Node i hangs off a random earlier node, so the edges always form a tree.
    return [[i, rng.int(0, i - 1)] for i in range(1, N)]


def deep_path(rng):
    # One long chain: a recursive walk would go N levels deep.
    return {"nums": [1] * N, "edges": [[i, i + 1] for i in range(N - 1)]}


def random_tree(rng):
    return {"nums": [rng.int(1, 50) for _ in range(N)], "edges": _random_parents(rng)}


def random_small_values(rng):
    return {"nums": [rng.int(1, 3) for _ in range(N)], "edges": _random_parents(rng)}
