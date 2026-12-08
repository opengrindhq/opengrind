"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_small(rng):
    # A small graph with a random color count, from one vertex up to twelve.
    n = rng.int(1, 12)
    edges = []
    for a in range(n):
        for b in range(a + 1, n):
            if rng.int(0, 2) == 0:
                edges.append([a, b])
    return {"n": n, "edges": edges, "m": rng.int(1, n)}


def dense_twenty(rng):
    # Every pair joined, and one color fewer than vertices: the answer is no.
    edges = []
    for a in range(20):
        for b in range(a + 1, 20):
            edges.append([a, b])
    return {"n": 20, "edges": edges, "m": 19}


def sparse_twenty(rng):
    # Twenty vertices, about one pair in four joined, with two to four colors.
    edges = []
    for a in range(20):
        for b in range(a + 1, 20):
            if rng.int(0, 3) == 0:
                edges.append([a, b])
    return {"n": 20, "edges": edges, "m": rng.int(2, 4)}


def bipartite_twenty(rng):
    # Even vertices join only odd vertices, so two colors always suffice.
    edges = []
    for a in range(0, 20, 2):
        for b in range(1, 20, 2):
            if rng.int(0, 1) == 0:
                edges.append([a, b])
    return {"n": 20, "edges": edges, "m": 2}
