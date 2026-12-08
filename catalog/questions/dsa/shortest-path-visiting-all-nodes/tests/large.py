"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 12


def _connected(rng, extra):
    # A random tree first, so every node is reachable; then some extra random edges.
    order = list(range(N))
    rng.shuffle(order)
    edges = set()
    for i in range(1, N):
        a = order[i]
        b = order[rng.int(0, i - 1)]
        edges.add((min(a, b), max(a, b)))
    for _ in range(extra):
        a = rng.int(0, N - 1)
        b = rng.int(0, N - 1)
        if a != b:
            edges.add((min(a, b), max(a, b)))
    graph = [[] for _ in range(N)]
    for a, b in sorted(edges):
        graph[a].append(b)
        graph[b].append(a)
    return {"graph": graph}


def random_tree(rng):
    return _connected(rng, 0)


def sparse_cycles(rng):
    return _connected(rng, 3)


def dense(rng):
    return _connected(rng, 30)
