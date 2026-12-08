"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def max_path(rng):
    # A single chain from node 1 to the last node: the deepest possible path.
    return {"n": N, "edges": [[i, i + 1] for i in range(1, N)]}


def random_tree(rng):
    # Each node hangs from a random earlier node, listed parent first.
    return {"n": N, "edges": [[rng.int(1, i - 1), i] for i in range(2, N + 1)]}


def shuffled_tree(rng):
    # Random tree with each edge's orientation flipped at random, then the edge list shuffled.
    edges = []
    for i in range(2, N + 1):
        parent = rng.int(1, i - 1)
        if rng.int(0, 1) == 0:
            edges.append([parent, i])
        else:
            edges.append([i, parent])
    rng.shuffle(edges)
    return {"n": N, "edges": edges}
