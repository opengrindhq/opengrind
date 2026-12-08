"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def large_random(rng):
    # Each new node hangs off a random earlier node, so the trees are shallow and bushy.
    edges1 = [[rng.int(0, i - 1), i] for i in range(1, N)]
    edges2 = [[rng.int(0, i - 1), i] for i in range(1, N)]
    return {"edges1": edges1, "edges2": edges2}


def large_path_star(rng):
    # A single path of 100,000 nodes, joined to a star with 100,000 nodes.
    edges1 = [[i, i + 1] for i in range(N - 1)]
    edges2 = [[0, i] for i in range(1, N)]
    return {"edges1": edges1, "edges2": edges2}


def large_two_paths(rng):
    # Two paths, each as long as the limit allows: the joins sit in the middle of each.
    edges1 = [[i, i + 1] for i in range(N - 1)]
    edges2 = [[i, i + 1] for i in range(N - 1)]
    return {"edges1": edges1, "edges2": edges2}
