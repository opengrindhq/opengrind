"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50


def random_graph(rng, percent):
    # Each pair of nodes shares an edge with the given chance, in percent.
    edges = [[] for _ in range(N)]
    for a in range(N):
        for b in range(a + 1, N):
            if rng.int(1, 100) <= percent:
                edges[a].append(b)
                edges[b].append(a)
    # Every node needs at least one neighbor.
    for a in range(N):
        if not edges[a]:
            b = (a + 1) % N
            edges[a].append(b)
            edges[b].append(a)
    return {"graph": [sorted(e) for e in edges]}


def random_sparse(rng):
    return random_graph(rng, 8)


def random_dense(rng):
    return random_graph(rng, 60)


def long_path(rng):
    # One chain through all 50 nodes with the hole in its middle, so the game lasts many moves.
    others = list(range(1, N))
    rng.shuffle(others)
    order = others[:24] + [0] + others[24:]
    edges = [[] for _ in range(N)]
    for a, b in zip(order, order[1:]):
        edges[a].append(b)
        edges[b].append(a)
    return {"graph": [sorted(e) for e in edges]}
