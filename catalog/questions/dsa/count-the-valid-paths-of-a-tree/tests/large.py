"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_tree(rng):
    # Each new node hangs off a random earlier node; the labels are shuffled so the shape isn't in label order.
    labels = list(range(1, N + 1))
    rng.shuffle(labels)
    edges = []
    for i in range(2, N + 1):
        parent = rng.int(1, i - 1)
        edges.append([labels[parent - 1], labels[i - 1]])
    return {"n": N, "edges": edges}


def chain(rng):
    # One path through all the nodes in label order.
    return {"n": N, "edges": [[i, i + 1] for i in range(1, N)]}


def star(rng):
    # Node 1 is joined to every other node.
    return {"n": N, "edges": [[1, i] for i in range(2, N + 1)]}
