"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _connected(rng, n, extra):
    # A random spanning tree first, so every branch can reach every other, then extra roads (repeats allowed).
    order = list(range(n))
    rng.shuffle(order)
    roads = []
    for i in range(1, n):
        roads.append([order[i], order[rng.int(0, i - 1)], rng.int(1, 1000)])
    for _ in range(extra):
        u = rng.int(0, n - 1)
        v = rng.int(0, n - 2)
        if v >= u:
            v += 1
        roads.append([u, v, rng.int(1, 1000)])
    return roads


def dense_ten(rng):
    return {"n": 10, "max_distance": rng.int(1000, 3000), "roads": _connected(rng, 10, 991)}


def tight_ten(rng):
    return {"n": 10, "max_distance": rng.int(300, 2000), "roads": _connected(rng, 10, 30)}
