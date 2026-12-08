"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_grid(rng):
    return {"grid": [[rng.int(1, 100) for _ in range(10)] for _ in range(10)]}


def top_grid(rng):
    # Every cell at the top value, so only one cell can ever be chosen.
    return {"grid": [[100] * 10 for _ in range(10)]}


def permutation_grid(rng):
    # Every row holds the same ten values in a new order, so the rows keep colliding.
    return {"grid": [rng.sample(list(range(1, 11)), 10) for _ in range(10)]}
