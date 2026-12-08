"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_tree(rng):
    # A random tree on the largest number of nodes, with the labels shuffled so the root is anywhere.
    labels = list(range(N))
    rng.shuffle(labels)
    edges = []
    for i in range(1, N):
        parent = rng.int(0, i - 1)
        edges.append([labels[parent], labels[i], rng.int(1, 1_000_000)])
    return {"edges": edges, "k": rng.int(1, 50)}


def long_path(rng):
    # One long path, so the tree is as deep as it can be, and only one edge per node may stay.
    labels = list(range(N))
    rng.shuffle(labels)
    edges = [[labels[i], labels[i + 1], rng.int(1, 1_000_000)] for i in range(N - 1)]
    return {"edges": edges, "k": 1}


def big_star(rng):
    # One hub joined to every other node, with a limit in the middle of the range.
    edges = [[0, i, rng.int(1, 1_000_000)] for i in range(1, N)]
    return {"edges": edges, "k": 50_000}
