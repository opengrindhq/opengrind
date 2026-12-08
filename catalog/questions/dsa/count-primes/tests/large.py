"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

LIMIT = 5000000


def limit_max(rng):
    # The largest n the statement allows.
    return {"n": LIMIT}


def limit_near(rng):
    # One below the largest n, so the answer is not the exact boundary case.
    return {"n": LIMIT - 1}


def limit_random(rng):
    # Anywhere in the top part of the range.
    return {"n": rng.int(3000000, LIMIT)}
