"""Generators for the large tests. Each takes the harness's seeded rng (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_tree(rng):
    # Each vertex joins an earlier one, so the edges form a tree with 100,000 vertices.
    n = 100000
    edges = [[rng.int(0, i - 1), i] for i in range(1, n)]
    rng.shuffle(edges)
    return {"n": n, "edges": edges, "has_apple": [rng.int(0, 2) == 0 for _ in range(n)]}


def path_tree(rng):
    # A single line of 100,000 vertices, with about half of them holding an apple.
    n = 100000
    return {"n": n, "edges": [[i, i + 1] for i in range(n - 1)], "has_apple": [rng.int(0, 1) == 1 for _ in range(n)]}


def star_tree(rng):
    # Every vertex hangs directly off vertex 0, and every vertex holds an apple.
    n = 100000
    return {"n": n, "edges": [[0, i] for i in range(1, n)], "has_apple": [True] * n}
