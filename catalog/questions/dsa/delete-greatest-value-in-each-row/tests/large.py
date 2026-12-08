"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50


def random_grid(rng):
    return {"grid": [[rng.int(1, 100) for _ in range(N)] for _ in range(N)]}


def all_hundred(rng):
    return {"grid": [[100] * N for _ in range(N)]}


def distinct_rows(rng):
    values = list(range(1, 101))
    return {"grid": [rng.sample(values, N) for _ in range(N)]}
