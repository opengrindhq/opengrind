"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected answers are computed by the build, never written here."""

N = 1000


def random_tree_plus_edge(rng):
    # A random rooted tree on N nodes, plus one random new edge, in a shuffled order.
    labels = list(range(1, N + 1))
    rng.shuffle(labels)
    edges = []
    for i in range(1, N):
        edges.append([labels[rng.int(0, i - 1)], labels[i]])
    present = set((u, v) for u, v in edges)
    while True:
        u = rng.int(1, N)
        v = rng.int(1, N)
        if u != v and (u, v) not in present:
            break
    edges.append([u, v])
    rng.shuffle(edges)
    return {"edges": edges}


def deep_chain_plus_edge(rng):
    # A single chain of N nodes, plus an edge from the bottom back up to a node in the chain.
    labels = list(range(1, N + 1))
    rng.shuffle(labels)
    edges = [[labels[i - 1], labels[i]] for i in range(1, N)]
    edges.append([labels[N - 1], labels[rng.int(1, N - 2)]])
    rng.shuffle(edges)
    return {"edges": edges}


def wide_star_plus_edge(rng):
    # One root with N - 1 children, plus an edge between two leaves.
    labels = list(range(1, N + 1))
    rng.shuffle(labels)
    root = labels[0]
    edges = [[root, labels[i]] for i in range(1, N)]
    u = labels[rng.int(1, N - 1)]
    v = labels[rng.int(1, N - 1)]
    while v == u:
        v = labels[rng.int(1, N - 1)]
    edges.append([u, v])
    rng.shuffle(edges)
    return {"edges": edges}
