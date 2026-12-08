"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50
SIZE = N * N


def random_grid(rng):
    # A random missing value, and a random repeated value that is never the same as the missing one.
    missing = rng.int(1, SIZE)
    repeated = rng.int(1, SIZE - 1)
    if repeated >= missing:
        repeated += 1
    values = [v for v in range(1, SIZE + 1) if v != missing] + [repeated]
    rng.shuffle(values)
    return {"grid": [values[i * N:(i + 1) * N] for i in range(N)]}


def corner_grid(rng):
    # The smallest value is missing and the largest is repeated, in a grid of the largest size.
    values = list(range(2, SIZE + 1)) + [SIZE]
    return {"grid": [values[i * N:(i + 1) * N] for i in range(N)]}
