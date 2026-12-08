"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_route(rng):
    # A random destination up to 15 by 15, with a random k among all of its routes.
    row = rng.int(1, 15)
    column = rng.int(1, 15)
    total = 1
    for i in range(1, row + 1):
        total = total * (column + i) // i
    k = rng.int(1, total)
    return {"destination": [row, column], "k": k}


def corner_route(rng):
    # The far corner of the largest grid allowed, with a random k among its routes.
    row = 15
    column = 15
    total = 1
    for i in range(1, row + 1):
        total = total * (column + i) // i
    k = rng.int(1, total)
    return {"destination": [row, column], "k": k}
