"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
MAX_WEIGHT = 100_000


def random_graph(rng):
    edges = []
    for _ in range(N):
        u = rng.int(0, N - 1)
        v = rng.int(0, N - 2)
        if v >= u:
            v += 1
        edges.append([u, v, rng.int(0, MAX_WEIGHT)])
    query = []
    for _ in range(N):
        s = rng.int(0, N - 1)
        t = rng.int(0, N - 2)
        if t >= s:
            t += 1
        query.append([s, t])
    return {"n": N, "edges": edges, "query": query}


def long_path(rng):
    # Every station is on one chain, so a walk from one end to the other passes through all the links.
    edges = [[i, i + 1, rng.int(0, MAX_WEIGHT)] for i in range(N - 1)]
    query = []
    for _ in range(N):
        s = rng.int(0, N - 1)
        t = rng.int(0, N - 2)
        if t >= s:
            t += 1
        query.append([s, t])
    return {"n": N, "edges": edges, "query": query}


def many_pieces(rng):
    # Blocks of 1,000 stations, with links only inside a block. Queries across blocks have no walk.
    edges = []
    for _ in range(N):
        base = rng.int(0, 99) * 1000
        u = base + rng.int(0, 999)
        v = base + rng.int(0, 998)
        if v >= u:
            v += 1
        edges.append([u, v, rng.int(0, MAX_WEIGHT)])
    query = []
    for _ in range(N):
        s = rng.int(0, N - 1)
        t = rng.int(0, N - 2)
        if t >= s:
            t += 1
        query.append([s, t])
    return {"n": N, "edges": edges, "query": query}
