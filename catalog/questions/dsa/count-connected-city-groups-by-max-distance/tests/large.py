"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_tree(rng):
    # Each city after the first joins a random earlier city.
    edges = []
    for child in range(2, 16):
        edges.append([rng.int(1, child - 1), child])
    return {"n": 15, "edges": edges}


def balanced_tree(rng):
    # City i joins city i // 2, which makes a full binary shape.
    return {"n": 15, "edges": [[child // 2, child] for child in range(2, 16)]}


def shuffled_path(rng):
    # One chain through all cities, with the labels in a random order.
    labels = list(range(1, 16))
    rng.shuffle(labels)
    return {"n": 15, "edges": [[labels[i], labels[i + 1]] for i in range(14)]}
