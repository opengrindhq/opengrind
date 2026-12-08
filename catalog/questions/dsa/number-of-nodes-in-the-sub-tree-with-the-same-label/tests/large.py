"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def large_path_same(rng):
    # A single long branch with one letter: every subtree is as deep as it is wide.
    return {"n": N, "edges": [[i, i + 1] for i in range(N - 1)], "labels": "a" * N}


def large_path_random(rng):
    labels = "".join(chr(97 + rng.int(0, 2)) for _ in range(N))
    return {"n": N, "edges": [[i, i + 1] for i in range(N - 1)], "labels": labels}


def large_star(rng):
    # One hub joined to every other node: every leaf's subtree is just itself.
    labels = "".join(chr(97 + rng.int(0, 2)) for _ in range(N))
    return {"n": N, "edges": [[0, i] for i in range(1, N)], "labels": labels}


def large_random_tree(rng):
    edges = []
    for i in range(1, N):
        parent = rng.int(0, i - 1)
        # Edges come in either order, so the code can't assume which end is the parent.
        edges.append([parent, i] if rng.int(0, 1) else [i, parent])
    labels = "".join(chr(97 + rng.int(0, 25)) for _ in range(N))
    return {"n": N, "edges": edges, "labels": labels}
