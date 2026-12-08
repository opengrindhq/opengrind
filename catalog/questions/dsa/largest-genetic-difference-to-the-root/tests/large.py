"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100000
Q = 30000


def _queries(rng):
    return [[rng.int(0, N - 1), rng.int(0, 200000)] for _ in range(Q)]


def chain(rng):
    # Every node hangs off the one before it: the path to the root is the whole tree.
    parents = [-1] + list(range(N - 1))
    return {"parents": parents, "queries": _queries(rng)}


def random_tree(rng):
    parents = [-1] + [rng.int(0, i - 1) for i in range(1, N)]
    return {"parents": parents, "queries": _queries(rng)}


def balanced(rng):
    # A complete binary tree: every path is about seventeen nodes long.
    parents = [-1] + [(i - 1) // 2 for i in range(1, N)]
    return {"parents": parents, "queries": _queries(rng)}
