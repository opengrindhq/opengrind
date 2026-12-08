"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_edges(rng):
    # Random pairs with no repeats: most nodes end up with an odd degree, so the answer is false.
    seen = set()
    edges = []
    while len(edges) < N:
        a = rng.int(1, N)
        b = rng.int(1, N)
        if a == b:
            continue
        key = (min(a, b), max(a, b))
        if key in seen:
            continue
        seen.add(key)
        edges.append([a, b])
    return {"n": N, "edges": edges}


def shuffled_path(rng):
    # One long path with its labels shuffled: two ends with degree 1, far apart, so the answer is true.
    labels = list(range(1, N + 1))
    rng.shuffle(labels)
    return {"n": N, "edges": [[labels[i], labels[i + 1]] for i in range(N - 1)]}


def shuffled_cycle(rng):
    # One cycle through every node with shuffled labels: every degree is 2, so the answer is true.
    labels = list(range(1, N + 1))
    rng.shuffle(labels)
    return {"n": N, "edges": [[labels[i], labels[(i + 1) % N]] for i in range(N)]}
