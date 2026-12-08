"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 200


def random_row(rng):
    return {"nums": [rng.int(1, 200) for _ in range(N)]}


def all_ones(rng):
    # Every position holds 1, so every split of the positions counts: the largest answer the statement allows.
    return {"nums": [1] * N}


def few_values(rng):
    # A handful of values with many repeats, so many pairs share one GCD.
    choices = [2, 3, 4, 6, 12, 200]
    return {"nums": [choices[rng.int(0, len(choices) - 1)] for _ in range(N)]}
