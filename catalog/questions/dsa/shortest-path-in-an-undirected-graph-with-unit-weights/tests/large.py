"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_graph(rng):
    # A small graph: one to twelve vertices, about one pair in three joined.
    n = rng.int(1, 12)
    edges = []
    for a in range(n):
        for b in range(a + 1, n):
            if rng.int(0, 2) == 0:
                edges.append([a, b])
    return {"n": n, "edges": edges}


def long_path(rng):
    # One chain through every vertex, so the farthest vertex is 9999 edges away.
    return {"n": 10000, "edges": [[i, i + 1] for i in range(9999)]}


def sparse_large(rng):
    # Ten thousand random edges. Some may repeat or loop back to their own vertex.
    edges = [[rng.int(0, 9999), rng.int(0, 9999)] for _ in range(10000)]
    return {"n": 10000, "edges": edges}


def ring_chords(rng):
    # A ring through every vertex, plus five thousand random chords across it.
    edges = [[i, (i + 1) % 10000] for i in range(10000)]
    edges += [[rng.int(0, 9999), rng.int(0, 9999)] for _ in range(5000)]
    return {"n": 10000, "edges": edges}
