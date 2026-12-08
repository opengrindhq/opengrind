"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000
MAX_ROADS = 2000


def random_graph(rng):
    # Random roads with at most four per node, random values at the limit, and a budget that varies.
    values = [rng.int(0, 100_000_000) for _ in range(N)]
    degree = [0] * N
    taken = set()
    edges = []
    tries = 0
    while len(edges) < MAX_ROADS and tries < 200_000:
        tries += 1
        u = rng.int(0, N - 1)
        v = rng.int(0, N - 1)
        if u == v:
            continue
        if u > v:
            u, v = v, u
        if degree[u] >= 4 or degree[v] >= 4 or (u, v) in taken:
            continue
        taken.add((u, v))
        degree[u] += 1
        degree[v] += 1
        edges.append([u, v, rng.int(10, 100)])
    return {"values": values, "edges": edges, "max_time": rng.int(60, 100)}


def ternary_tree(rng):
    # Node i hangs under node (i - 1) // 3, so each node has at most three children and one parent.
    # Every road takes 10 seconds, so a trip can make at most ten roads.
    values = [100_000_000] * N
    edges = [[(i - 1) // 3, i, 10] for i in range(1, N)]
    return {"values": values, "edges": edges, "max_time": 100}
