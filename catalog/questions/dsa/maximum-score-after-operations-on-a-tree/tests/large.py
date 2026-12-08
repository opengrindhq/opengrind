"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 20_000


def deep_chain(rng):
    # A single path of 20,000 nodes from the root down: any walk that recurses per node goes 20,000 deep.
    edges = [[i, i + 1] for i in range(N - 1)]
    values = [rng.int(1, 1_000_000_000) for _ in range(N)]
    return {"edges": edges, "values": values}


def random_tree(rng):
    # Each node hangs from a random earlier node. Labels are shuffled, but the root stays node 0.
    labels = list(range(1, N))
    rng.shuffle(labels)
    labels = [0] + labels
    edges = []
    for i in range(1, N):
        parent = rng.int(0, i - 1)
        edges.append([labels[parent], labels[i]])
    values = [rng.int(1, 1_000_000_000) for _ in range(N)]
    return {"edges": edges, "values": values}


def wide_star(rng):
    # The root with every other node as a leaf, and every value at the limit.
    edges = [[0, i] for i in range(1, N)]
    values = [1_000_000_000] * N
    return {"edges": edges, "values": values}
