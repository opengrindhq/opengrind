"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def long_path(rng):
    # One long path with shuffled labels: every inner vertex is a cut point and the walk goes 10,000 deep.
    order = list(range(N))
    rng.shuffle(order)
    return {"n": N, "edges": [[order[i], order[i + 1]] for i in range(N - 1)]}


def random_tree_plus_one(rng):
    # A random tree on every vertex, plus one extra edge that closes a single cycle.
    edges = [[rng.int(0, i - 1), i] for i in range(1, N)]
    u = rng.int(0, N - 1)
    v = rng.int(0, N - 1)
    if v == u:
        v = (u + 1) % N
    edges.append([u, v])
    rng.shuffle(edges)
    return {"n": N, "edges": edges}


def big_cycle(rng):
    # One cycle through every vertex: no vertex is a cut point.
    return {"n": N, "edges": [[i, (i + 1) % N] for i in range(N)]}
