"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000


def long_chain(rng):
    order = list(range(1, N))
    rng.shuffle(order)
    order = [0] + order
    edges = [[order[i], order[i + 1]] for i in range(N - 1)]
    rng.shuffle(edges)
    return {"n": N, "edges": edges, "restricted": [order[60_000]]}


def random_tree(rng):
    labels = list(range(1, N))
    rng.shuffle(labels)
    labels = [0] + labels
    edges = []
    for i in range(1, N):
        a, b = labels[i], labels[rng.int(0, i - 1)]
        edges.append([a, b] if rng.int(0, 1) == 0 else [b, a])
    rng.shuffle(edges)
    return {"n": N, "edges": edges, "restricted": rng.sample(list(range(1, N)), 30_000)}
