"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def reverse_chain(rng):
    # Every road points back toward vertex 0, so only the last vertex reaches all the others.
    return {"n": N, "edges": [[i + 1, i] for i in range(N - 1)]}


def star_with_extras(rng):
    # One hub has a road to every other vertex. Random roads are added on top, so some vertices
    # may reach the hub back.
    hub = rng.int(0, N - 1)
    edges = [[hub, v] for v in range(N) if v != hub]
    for _ in range(N):
        edges.append([rng.int(0, N - 1), rng.int(0, N - 1)])
    return {"n": N, "edges": edges}


def random_ring(rng):
    # One loop through every vertex, visited in a random order.
    order = list(range(N))
    rng.shuffle(order)
    return {"n": N, "edges": [[order[i], order[(i + 1) % N]] for i in range(N)]}
