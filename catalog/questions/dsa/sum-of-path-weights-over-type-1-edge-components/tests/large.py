# Generators for the large and random tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

N = 100_000


def random_large(rng):
    # A random tree on shuffled labels, with random types and weights.
    n = N
    labels = list(range(1, n + 1))
    rng.shuffle(labels)
    edges = []
    for i in range(1, n):
        parent = rng.int(0, i - 1)
        edges.append([labels[i], labels[parent], rng.int(0, 1), rng.int(0, 1000)])
    return {"n": n, "edges": edges}


def full_path(rng):
    # One long path of type 1 edges, all at the weight limit: the largest possible total.
    n = N
    edges = [[i, i + 1, 1, 1000] for i in range(1, n)]
    return {"n": n, "edges": edges}


def star_large(rng):
    # Every vertex hangs off vertex 1 by a type 1 edge with a random weight.
    n = N
    edges = [[1, i, 1, rng.int(0, 1000)] for i in range(2, n + 1)]
    return {"n": n, "edges": edges}


def deep_chain(rng):
    # A long chain of 2,000 vertices, mostly type 1 edges, on shuffled labels.
    n = 2000
    labels = list(range(1, n + 1))
    rng.shuffle(labels)
    edges = []
    for i in range(1, n):
        t = 0 if rng.int(0, 4) == 0 else 1
        edges.append([labels[i - 1], labels[i], t, rng.int(0, 1000)])
    return {"n": n, "edges": edges}


def random_small(rng):
    # A small random tree with random types and weights.
    n = 60
    labels = list(range(1, n + 1))
    rng.shuffle(labels)
    edges = []
    for i in range(1, n):
        parent = rng.int(0, i - 1)
        edges.append([labels[i], labels[parent], rng.int(0, 1), rng.int(0, 1000)])
    return {"n": n, "edges": edges}
