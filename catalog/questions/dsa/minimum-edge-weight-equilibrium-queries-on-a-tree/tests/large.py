"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_tree(rng):
    # Every node attaches to a random earlier node, so the tree is bushy and shallow.
    n = 10000
    edges = [[rng.int(0, i - 1), i, rng.int(1, 26)] for i in range(1, n)]
    queries = [[rng.int(0, n - 1), rng.int(0, n - 1)] for _ in range(20000)]
    return {"n": n, "edges": edges, "queries": queries}


def chain_tree(rng):
    # One long path: every query can cross thousands of edges.
    n = 10000
    edges = [[i - 1, i, rng.int(1, 26)] for i in range(1, n)]
    queries = [[rng.int(0, n - 1), rng.int(0, n - 1)] for _ in range(20000)]
    return {"n": n, "edges": edges, "queries": queries}


def star_tree(rng):
    # Every node hangs off node 0, so most paths are only two edges long.
    n = 10000
    edges = [[0, i, rng.int(1, 26)] for i in range(1, n)]
    queries = [[rng.int(0, n - 1), rng.int(0, n - 1)] for _ in range(20000)]
    return {"n": n, "edges": edges, "queries": queries}


def small_random(rng):
    n = 40
    edges = [[rng.int(0, i - 1), i, rng.int(1, 26)] for i in range(1, n)]
    queries = [[rng.int(0, n - 1), rng.int(0, n - 1)] for _ in range(15)]
    return {"n": n, "edges": edges, "queries": queries}
