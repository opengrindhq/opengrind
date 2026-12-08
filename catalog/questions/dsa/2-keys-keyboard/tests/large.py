"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected outputs are computed by the build, never written here."""


def at_limit(rng):
    # The largest screen the statement allows.
    return {"n": 1000}


def random_large(rng):
    # A random screen size near the top of the range, kept clear of the fixed tests above.
    return {"n": rng.int(700, 998)}
