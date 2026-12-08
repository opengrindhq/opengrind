"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def limit_max(rng):
    # The largest n the statement allows: 1,430 well-formed strings, each 16 characters long.
    return {"n": 8}


def limit_seven(rng):
    # One below the largest n, a different output size.
    return {"n": 7}
