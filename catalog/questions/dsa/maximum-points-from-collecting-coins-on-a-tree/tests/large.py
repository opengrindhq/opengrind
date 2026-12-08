"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_tree(rng):
    # Each node after the first hangs off a random earlier node; the labels are then shuffled, the root stays 0.
    parent = [0] + [rng.int(0, i - 1) for i in range(1, N)]
    labels = list(range(1, N))
    rng.shuffle(labels)
    names = [0] + labels
    edges = [[names[i], names[parent[i]]] for i in range(1, N)]
    return {"edges": edges, "coins": [rng.int(0, 10_000) for _ in range(N)], "k": rng.int(0, 10_000)}


def path_tree(rng):
    # One chain of 10^5 nodes: the deepest tree the limits allow.
    return {"edges": [[i, i + 1] for i in range(N - 1)], "coins": [rng.int(9_000, 10_000) for _ in range(N)], "k": rng.int(0, 10_000)}


def star_tree(rng):
    # Every node hangs off the root.
    return {"edges": [[0, i] for i in range(1, N)], "coins": [rng.int(0, 10_000) for _ in range(N)], "k": 10_000}
