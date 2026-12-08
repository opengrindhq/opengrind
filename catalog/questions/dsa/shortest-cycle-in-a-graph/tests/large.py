"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def big_ring(rng):
    # One loop through all 1000 vertices, with the labels scrambled so the loop is not in order.
    order = list(range(N))
    rng.shuffle(order)
    return {"n": N, "edges": [[order[i], order[(i + 1) % N]] for i in range(N)]}


def random_sparse(rng):
    # 1000 random edges between 1000 vertices, so a few loops appear by chance.
    seen = set()
    edges = []
    while len(edges) < 1000:
        u, v = rng.int(0, N - 1), rng.int(0, N - 1)
        if u == v:
            continue
        key = (min(u, v), max(u, v))
        if key in seen:
            continue
        seen.add(key)
        edges.append([u, v])
    return {"n": N, "edges": edges}


def tree_plus_one(rng):
    # A random tree on 1000 vertices (no loops), plus one extra edge that closes exactly one loop.
    edges = [[rng.int(0, i - 1), i] for i in range(1, N)]
    tree = set((min(a, b), max(a, b)) for a, b in edges)
    while True:
        u, v = rng.int(0, N - 1), rng.int(0, N - 1)
        if u != v and (min(u, v), max(u, v)) not in tree:
            edges.append([u, v])
            return {"n": N, "edges": edges}
