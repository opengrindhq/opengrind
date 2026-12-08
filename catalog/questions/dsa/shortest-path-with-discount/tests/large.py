# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
N = 100_000
M = 200_000


def random_graph(rng):
    # A chain 1 -> 2 -> ... -> n keeps node n reachable; the other edges go anywhere, never from a node to itself.
    edges = [[i, i + 1, rng.int(1, 1_000_000)] for i in range(1, N)]
    for _ in range(M - (N - 1)):
        u = rng.int(1, N)
        v = rng.int(1, N - 1)
        if v >= u:
            v += 1
        edges.append([u, v, rng.int(1, 1_000_000)])
    return {"n": N, "edges": edges}


def long_chain(rng):
    # Only the chain: the only route to node n uses all 99,999 edges.
    return {"n": N, "edges": [[i, i + 1, rng.int(1, 1_000_000)] for i in range(1, N)]}


def all_max(rng):
    # Every weight at the limit, with extra shortcut edges that also cost the maximum.
    edges = [[i, i + 1, 1_000_000] for i in range(1, N)]
    for _ in range(M - (N - 1)):
        u = rng.int(1, N)
        v = rng.int(1, N - 1)
        if v >= u:
            v += 1
        edges.append([u, v, 1_000_000])
    return {"n": N, "edges": edges}
