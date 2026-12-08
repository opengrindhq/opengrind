"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 30_000


def _shuffled_labels(rng):
    labels = list(range(N))
    rng.shuffle(labels)
    return labels


def deep_path(rng):
    labels = _shuffled_labels(rng)
    return {"n": N, "edges": [[labels[i], labels[i + 1]] for i in range(N - 1)]}


def random_tree(rng):
    labels = _shuffled_labels(rng)
    edges = []
    for i in range(1, N):
        a, b = labels[rng.int(0, i - 1)], labels[i]
        edges.append([a, b] if rng.int(0, 1) else [b, a])
    return {"n": N, "edges": edges}


def big_star(rng):
    centre = rng.int(0, N - 1)
    return {"n": N, "edges": [[centre, x] for x in range(N) if x != centre]}


def balanced_tree(rng):
    labels = _shuffled_labels(rng)
    return {"n": N, "edges": [[labels[(i - 1) // 2], labels[i]] for i in range(1, N)]}
