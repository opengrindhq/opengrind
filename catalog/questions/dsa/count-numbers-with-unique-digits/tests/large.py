"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def seven_digits(rng):
    return {"n": 7}


def eight_digits(rng):
    return {"n": 8}
