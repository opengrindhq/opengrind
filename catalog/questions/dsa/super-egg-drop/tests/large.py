"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def max_eggs(rng):
    return {"k": 100, "n": 10_000}


def one_egg_max(rng):
    return {"k": 1, "n": 10_000}


def random_large(rng):
    return {"k": rng.int(1, 100), "n": rng.int(5_000, 10_000)}
