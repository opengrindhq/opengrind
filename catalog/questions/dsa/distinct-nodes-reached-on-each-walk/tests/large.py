"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_arrows(rng):
    # Each arrow goes to a random node other than its own, so walks wander for a few hundred steps.
    edges = []
    for i in range(N):
        j = rng.int(0, N - 2)
        edges.append(j if j < i else j + 1)
    return {"edges": edges}


def long_tail(rng):
    # One chain through every node, ending in a loop of two. The walk from the first node visits all of them.
    order = list(range(N))
    rng.shuffle(order)
    edges = [0] * N
    for k in range(N - 2):
        edges[order[k]] = order[k + 1]
    edges[order[N - 2]] = order[N - 1]
    edges[order[N - 1]] = order[N - 2]
    return {"edges": edges}


def short_loops(rng):
    # Every node sits on a loop of 2 to 40 nodes; the loops are separate from one another.
    order = list(range(N))
    rng.shuffle(order)
    edges = [0] * N
    start = 0
    while start < N:
        size = min(rng.int(2, 40), N - start)
        if N - start - size == 1:
            size += 1  # a last loop of one node would point at itself
        for k in range(size):
            edges[order[start + k]] = order[start + (k + 1) % size]
        start += size
    return {"edges": edges}
