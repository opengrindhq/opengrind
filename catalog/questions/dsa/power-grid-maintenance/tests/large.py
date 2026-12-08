"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""


def random_grid(rng):
    c = 100000
    connections = []
    for _ in range(100000):
        a = rng.int(1, c)
        b = rng.int(1, c - 1)
        if b >= a:
            b += 1
        connections.append([a, b])
    queries = [[rng.int(1, 2), rng.int(1, c)] for _ in range(100000)]
    return {"c": c, "connections": connections, "queries": queries}


def chain_grid(rng):
    # One long chain of stations, joined in shuffled order. Stations go offline from 1 upward,
    # and each query asks about station 1, so the answer keeps moving along the chain.
    c = 100000
    connections = [[i, i + 1] for i in range(1, c)]
    rng.shuffle(connections)
    queries = []
    for k in range(1, 50001):
        queries.append([2, k])
        queries.append([1, 1])
    return {"c": c, "connections": connections, "queries": queries}


def all_online(rng):
    # No connections, so every station is its own grid. Queries spread across all stations.
    c = 100000
    queries = [[1, (i * 7919) % 100000 + 1] for i in range(100000)]
    return {"c": c, "connections": [], "queries": queries}
