"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def max_few_visible(rng):
    return {"n": 1000, "k": rng.int(1, 4)}


def max_middle_visible(rng):
    return {"n": 1000, "k": rng.int(300, 700)}


def random_size(rng):
    n = rng.int(900, 999)
    return {"n": n, "k": rng.int(1, n)}
