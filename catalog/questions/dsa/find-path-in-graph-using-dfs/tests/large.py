"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 1000


def chain_path(rng):
    # One line of vertices: the walk from one end goes all the way to the other.
    edges = [[i, i + 1] for i in range(N - 1)]
    return {"n": N, "edges": edges, "start": 0, "target": N - 1}


def random_graph(rng):
    # Random simple graph with 60,000 distinct edges.
    seen = set()
    edges = []
    while len(edges) < 60000:
        a = rng.int(0, N - 1)
        b = rng.int(0, N - 1)
        if a == b:
            continue
        key = (min(a, b), max(a, b))
        if key in seen:
            continue
        seen.add(key)
        edges.append([a, b])
    return {"n": N, "edges": edges, "start": rng.int(0, N - 1), "target": rng.int(0, N - 1)}


def binary_tree(rng):
    # A complete binary tree on 1000 vertices, with edges listed parent first.
    edges = [[(i - 1) // 2, i] for i in range(1, N)]
    return {"n": N, "edges": edges, "start": rng.int(0, N - 1), "target": rng.int(0, N - 1)}
