"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def big_random(rng):
    return {"n": rng.int(100_000_000, 999_999_999)}


def top_random(rng):
    return {"n": rng.int(900_000_000, 999_999_998)}
