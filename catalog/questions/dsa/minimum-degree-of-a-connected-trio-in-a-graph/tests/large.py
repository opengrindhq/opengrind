"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 400


def _every_pair():
    return [[u, v] for u in range(1, N + 1) for v in range(u + 1, N + 1)]


def complete_graph(rng):
    # Every pair is joined, so every trio has the same degree: 3 * 399 - 6.
    return {"n": N, "edges": _every_pair()}


def dense_random(rng):
    return {"n": N, "edges": rng.sample(_every_pair(), 40000)}


def sparse_random(rng):
    return {"n": N, "edges": rng.sample(_every_pair(), 1500)}
