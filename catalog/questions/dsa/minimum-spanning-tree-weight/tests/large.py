"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 1_000
E = 10_000
W = 100_000


def random_connected(rng):
    edges = []
    seen = set()
    for i in range(1, N):
        p = rng.int(0, i - 1)
        edges.append([p, i, rng.int(1, W)])
        seen.add((p, i))
    while len(edges) < E:
        u = rng.int(0, N - 1)
        v = rng.int(0, N - 1)
        key = (min(u, v), max(u, v))
        if u == v or key in seen:
            continue
        seen.add(key)
        edges.append([u, v, rng.int(1, W)])
    return {"n": N, "edges": edges}


def equal_weight_graph(rng):
    edges = []
    seen = set()
    for i in range(1, N):
        p = rng.int(0, i - 1)
        edges.append([p, i, W])
        seen.add((p, i))
    while len(edges) < E:
        u = rng.int(0, N - 1)
        v = rng.int(0, N - 1)
        key = (min(u, v), max(u, v))
        if u == v or key in seen:
            continue
        seen.add(key)
        edges.append([u, v, W])
    return {"n": N, "edges": edges}


def long_path_weights(rng):
    return {"n": N, "edges": [[i, i + 1, rng.int(1, W)] for i in range(N - 1)]}
