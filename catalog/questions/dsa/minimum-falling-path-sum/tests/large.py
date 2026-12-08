"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_grid(rng):
    return {"matrix": [[rng.int(-100, 100) for _ in range(N)] for _ in range(N)]}


def all_low(rng):
    # Every cell at the lowest value: many paths tie, and the answer is at the limit.
    return {"matrix": [[-100] * N for _ in range(N)]}


def wave(rng):
    # A fixed pattern spread over the whole value range, so the cheapest path has to zig-zag.
    return {"matrix": [[(i * 37 + j * 53) % 201 - 100 for j in range(N)] for i in range(N)]}
