"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 2000


def random_tree(rng):
    # Each new node joins one of the earlier nodes, so the result is always a tree.
    edges = [[rng.int(0, i - 1), i] for i in range(1, N)]
    rng.shuffle(edges)
    return {"n": N, "edges": edges}


def path_cycle(rng):
    # A path through all the nodes, with its two ends joined, which makes one loop.
    edges = [[i, i + 1] for i in range(N - 1)] + [[0, N - 1]]
    return {"n": N, "edges": edges}


def two_paths(rng):
    # Two separate paths of 1,000 nodes each, with one node missing from the joins.
    half = N // 2
    edges = [[i, i + 1] for i in range(half - 1)] + [[i, i + 1] for i in range(half, N - 1)]
    return {"n": N, "edges": edges}


def big_star(rng):
    center = rng.int(0, N - 1)
    edges = [[center, i] for i in range(N) if i != center]
    rng.shuffle(edges)
    return {"n": N, "edges": edges}
