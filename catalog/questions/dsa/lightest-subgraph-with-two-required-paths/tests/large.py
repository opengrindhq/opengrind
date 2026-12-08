"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100000


def random_graph(rng):
    edges = []
    for _ in range(N):
        a = rng.int(0, N - 1)
        b = rng.int(0, N - 1)
        while b == a:
            b = rng.int(0, N - 1)
        edges.append([a, b, rng.int(1, 100000)])
    src1, src2, dest = rng.sample(range(N), 3)
    return {"n": N, "edges": edges, "src1": src1, "src2": src2, "dest": dest}


def long_chain(rng):
    # A path through every node. The edges are shuffled, so a sweep that only goes in list order gets no help.
    edges = [[i, i + 1, rng.int(1, 100000)] for i in range(N - 1)]
    rng.shuffle(edges)
    return {"n": N, "edges": edges, "src1": 0, "src2": rng.int(1, N - 2), "dest": N - 1}


def small_random(rng):
    n = rng.int(3, 8)
    edges = []
    for _ in range(rng.int(0, 12)):
        a = rng.int(0, n - 1)
        b = rng.int(0, n - 1)
        while b == a:
            b = rng.int(0, n - 1)
        edges.append([a, b, rng.int(1, 9)])
    src1, src2, dest = rng.sample(range(n), 3)
    return {"n": n, "edges": edges, "src1": src1, "src2": src2, "dest": dest}
