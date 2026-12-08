"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def long_path(rng):
    # One line of 500 nodes: every node is a group of its own, starting from one end.
    return {"n": 500, "edges": [[i, i + 1] for i in range(1, 500)]}


def bipartite_dense(rng):
    # 500 nodes split at random into two sides of 250, with 10,000 distinct edges that all cross between the sides.
    labels = list(range(1, 501))
    rng.shuffle(labels)
    left, right = labels[:250], labels[250:]
    chosen = set()
    edges = []
    while len(edges) < 10000:
        a = left[rng.int(0, 249)]
        b = right[rng.int(0, 249)]
        if (a, b) not in chosen:
            chosen.add((a, b))
            edges.append([a, b])
    return {"n": 500, "edges": edges}


def bipartite_with_odd_edge(rng):
    # The same kind of graph, with one extra edge inside a side. That edge closes an odd loop.
    labels = list(range(1, 501))
    rng.shuffle(labels)
    left, right = labels[:250], labels[250:]
    chosen = set()
    edges = []
    while len(edges) < 9999:
        a = left[rng.int(0, 249)]
        b = right[rng.int(0, 249)]
        if (a, b) not in chosen:
            chosen.add((a, b))
            edges.append([a, b])
    edges.append([left[0], left[1]])
    return {"n": 500, "edges": edges}


def random_tree(rng):
    # A random tree on 500 nodes: each node joins one of the earlier nodes, so the graph is one piece.
    edges = []
    for node in range(2, 501):
        edges.append([rng.int(1, node - 1), node])
    return {"n": 500, "edges": edges}
