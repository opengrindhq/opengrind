"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def top_value(rng):
    return {"num": 1000}


def near_top(rng):
    return {"num": rng.int(900, 998)}


def low_random(rng):
    return {"num": rng.int(200, 240)}
