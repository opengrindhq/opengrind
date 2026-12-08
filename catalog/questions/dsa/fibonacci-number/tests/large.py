"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def high_position(rng):
    return {"n": 27}


def random_position(rng):
    return {"n": 26}
