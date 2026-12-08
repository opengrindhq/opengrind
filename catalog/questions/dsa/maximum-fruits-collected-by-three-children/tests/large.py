"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_grid(rng):
    return {"fruits": [[rng.int(0, 1000) for _ in range(N)] for _ in range(N)]}


def full_grid(rng):
    # Every room at the limit: the largest possible amount in each room.
    return {"fruits": [[1000] * N for _ in range(N)]}


def ramp_grid(rng):
    return {"fruits": [[min(1000, i + j) for j in range(N)] for i in range(N)]}
