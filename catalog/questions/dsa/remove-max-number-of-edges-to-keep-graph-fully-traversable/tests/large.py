"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def shared_tree(rng):
    # A random tree that both travellers can use, plus one extra road only the first traveller can use.
    n = 100_000
    edges = [[3, rng.int(1, v - 1), v] for v in range(2, n + 1)]
    edges.append([1, 1, 2])
    return {"n": n, "edges": edges}


def split_roads(rng):
    # Each traveller has their own random tree of roads and no shared road at all.
    n = 50_000
    edges = [[1, rng.int(1, v - 1), v] for v in range(2, n + 1)]
    edges += [[2, rng.int(1, v - 1), v] for v in range(2, n + 1)]
    return {"n": n, "edges": edges}


def random_sparse(rng):
    # Far too few roads to connect everyone, so the answer is -1.
    n = 100_000
    seen = set()
    edges = []
    while len(edges) < 50_000:
        kind = rng.int(1, 3)
        a = rng.int(1, n)
        b = rng.int(1, n)
        if a == b:
            continue
        u, v = min(a, b), max(a, b)
        if (kind, u, v) in seen:
            continue
        seen.add((kind, u, v))
        edges.append([kind, u, v])
    return {"n": n, "edges": edges}
