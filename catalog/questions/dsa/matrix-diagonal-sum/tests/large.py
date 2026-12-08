"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_grid(rng):
    return {"mat": [[rng.int(1, 100) for _ in range(N)] for _ in range(N)]}


def full_grid(rng):
    # Every cell at the limit. N is even, so the two diagonals share no cell and all 200 cells count.
    return {"mat": [[100] * N for _ in range(N)]}


def ramp_grid(rng):
    return {"mat": [[(i + j) % 100 + 1 for j in range(N)] for i in range(N)]}
