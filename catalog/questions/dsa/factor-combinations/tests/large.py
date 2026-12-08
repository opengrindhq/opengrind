"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def near_limit(rng):
    return {"n": rng.int(9_000_000, 10_000_000)}


def power_of_two(rng):
    return {"n": 2 ** 23}
