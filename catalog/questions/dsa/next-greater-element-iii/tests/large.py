"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_value(rng):
    return {"n": rng.int(1, 2_147_483_647)}


def near_limit(rng):
    return {"n": rng.int(2_100_000_000, 2_147_483_647)}
