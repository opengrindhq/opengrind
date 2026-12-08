"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50


def random_grid(rng):
    return {"grid": [[rng.int(0, 50) for _ in range(N)] for _ in range(N)]}


def sparse_grid(rng):
    # Most cells are empty; about one in five holds a tower.
    return {"grid": [[rng.int(1, 50) if rng.int(0, 4) == 0 else 0 for _ in range(N)] for _ in range(N)]}


def full_grid(rng):
    # Every tower at the limit: the largest possible answer.
    return {"grid": [[50] * N for _ in range(N)]}
