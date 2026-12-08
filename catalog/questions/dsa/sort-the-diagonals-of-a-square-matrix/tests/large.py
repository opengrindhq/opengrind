"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_grid(rng):
    return {"grid": [[rng.int(-100000, 100000) for _ in range(10)] for _ in range(10)]}


def patterned_grid(rng):
    # Values spread across -100,000 to 100,000 with no obvious order.
    return {"grid": [[(i * 7919 + j * 104729) % 200001 - 100000 for j in range(10)] for i in range(10)]}
