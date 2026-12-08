"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_large(rng):
    # Starts with a rising run and ends with a falling one, so a mountain is always there.
    middle = [rng.int(1, 1_000_000_000) for _ in range(N - 5)]
    return {"nums": [1, 2, 3] + middle + [2, 1]}


def shuffled_large(rng):
    # Every value once, in random order: a long mountain hides somewhere in the shuffle.
    values = list(range(1, N + 1))
    rng.shuffle(values)
    return {"nums": values}


def tied_large(rng):
    # Only five distinct values in the middle, so equal neighbours are everywhere.
    middle = [rng.int(1, 5) for _ in range(N - 5)]
    return {"nums": [1, 2, 3] + middle + [2, 1]}
