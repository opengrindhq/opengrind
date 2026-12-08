"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_graph(rng):
    edges = []
    for i in range(N):
        if rng.int(0, 9) == 0:
            edges.append(-1)
        else:
            j = rng.int(0, N - 1)
            edges.append(j if j != i else (i + 1) % N)
    return {"edges": edges}


def one_big_ring(rng):
    # Shuffled labels, so the ring doesn't follow the array order.
    order = list(range(N))
    rng.shuffle(order)
    edges = [0] * N
    for k in range(N):
        edges[order[k]] = order[(k + 1) % N]
    return {"edges": edges}


def long_tail(rng):
    # A chain of 99,990 nodes leads into a loop of the last ten nodes in the chain.
    order = list(range(N))
    rng.shuffle(order)
    edges = [-1] * N
    for k in range(N - 1):
        edges[order[k]] = order[k + 1]
    edges[order[N - 1]] = order[N - 10]
    return {"edges": edges}
