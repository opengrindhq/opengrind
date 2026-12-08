"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def _labels(rng):
    # Every node gets a label from 0 to N - 1, in random order.
    labels = list(range(N))
    rng.shuffle(labels)
    return labels


def random_tree(rng):
    # Each new node joins a random earlier node: bushy, and only a few dozen edges deep.
    labels = _labels(rng)
    edges = [[labels[i], labels[rng.int(0, i - 1)]] for i in range(1, N)]
    return {"n": N, "edges": edges}


def path_line(rng):
    # One line through every node, so the longest path runs end to end.
    labels = _labels(rng)
    edges = [[labels[i - 1], labels[i]] for i in range(1, N)]
    rng.shuffle(edges)
    return {"n": N, "edges": edges}


def star(rng):
    # One centre joined to every other node.
    labels = _labels(rng)
    edges = [[labels[0], labels[i]] for i in range(1, N)]
    return {"n": N, "edges": edges}
