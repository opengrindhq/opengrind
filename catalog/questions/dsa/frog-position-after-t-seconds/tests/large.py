"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_tree(rng):
    # Each new vertex hangs off a random earlier one, under shuffled labels, so the shape is random.
    labels = list(range(1, N + 1))
    rng.shuffle(labels)
    edges = []
    for i in range(1, N):
        edges.append([labels[rng.int(0, i - 1)], labels[i]])
    return {"n": N, "edges": edges, "t": 50, "target": labels[rng.int(0, N - 1)]}


def long_line(rng):
    # A straight line 1 - 2 - ... - 100. After 50 seconds the frog is on vertex 51.
    edges = [[i, i + 1] for i in range(1, N)]
    return {"n": N, "edges": edges, "t": 50, "target": 51}


def big_star(rng):
    # Vertex 1 joins every other vertex. The frog picks one leaf at second 1 and stays there for good.
    edges = [[1, i] for i in range(2, N + 1)]
    return {"n": N, "edges": edges, "t": 50, "target": rng.int(2, N)}
