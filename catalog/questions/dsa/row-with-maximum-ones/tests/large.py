"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_grid(rng):
    return {"mat": [[rng.int(0, 1) for _ in range(N)] for _ in range(N)]}


def all_ones_grid(rng):
    return {"mat": [[1] * N for _ in range(N)]}


def rising_grid(rng):
    # Row i holds i + 1 ones, so the last row has the most.
    return {"mat": [[1] * (i + 1) + [0] * (N - 1 - i) for i in range(N)]}


def falling_grid(rng):
    # Row i holds 100 - i ones, so the first row has the most.
    return {"mat": [[1] * (N - i) + [0] * i for i in range(N)]}
