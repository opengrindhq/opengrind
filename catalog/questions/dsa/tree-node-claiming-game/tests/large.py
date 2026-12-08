# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Every tree has 8 nodes, the largest size in the constraints. Labels are shuffled so the shape is not visible.


def random_tree_a(rng):
    n = 8
    labels = list(range(n))
    rng.shuffle(labels)
    edges = []
    for i in range(1, n):
        parent = rng.int(0, i - 1)
        edges.append([labels[parent], labels[i]])
    return {"n": n, "edges": edges, "start": labels[rng.int(0, n - 1)]}


def random_tree_b(rng):
    n = 8
    labels = list(range(n))
    rng.shuffle(labels)
    edges = []
    for i in range(1, n):
        parent = rng.int(0, i - 1)
        edges.append([labels[parent], labels[i]])
    return {"n": n, "edges": edges, "start": labels[rng.int(0, n - 1)]}


def long_path_c(rng):
    n = 8
    labels = list(range(n))
    rng.shuffle(labels)
    edges = [[labels[i], labels[i + 1]] for i in range(n - 1)]
    return {"n": n, "edges": edges, "start": labels[rng.int(0, n - 1)]}
