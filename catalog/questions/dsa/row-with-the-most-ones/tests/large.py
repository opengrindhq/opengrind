"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_rows(rng):
    # Every row is zeros then ones, with a random number of ones.
    rows = []
    for _ in range(N):
        ones = rng.int(0, N)
        rows.append([0] * (N - ones) + [1] * ones)
    return {"mat": rows}


def no_ones(rng):
    return {"mat": [[0] * N for _ in range(N)]}


def all_ones(rng):
    return {"mat": [[1] * N for _ in range(N)]}
