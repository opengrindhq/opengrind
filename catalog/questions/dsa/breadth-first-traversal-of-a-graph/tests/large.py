"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def long_chain(rng):
    # One path 0 -> 1 -> ... -> 99,999. The line never holds more than one vertex.
    return {"adj": [[i + 1] for i in range(N - 1)] + [[]]}


def long_star(rng):
    # Vertex 0 points at every other vertex, so the line holds nearly all of them before any is taken off.
    return {"adj": [list(range(1, N))] + [[] for _ in range(N - 1)]}


def long_random(rng):
    # Every vertex points at two random vertices: 200,000 entries in all, with repeats, cycles and gaps.
    return {"adj": [[rng.int(0, N - 1), rng.int(0, N - 1)] for _ in range(N)]}
