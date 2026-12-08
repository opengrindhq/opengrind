"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def full_range(rng):
    # The longest run allowed: every ball from 1 to 100000.
    return {"low_limit": 1, "high_limit": 100000}


def random_window(rng):
    # A random run of at least 50001 balls.
    low = rng.int(1, 50000)
    high = rng.int(low + 50000, 100000)
    return {"low_limit": low, "high_limit": high}


def random_high(rng):
    # A random start in the top half, running to the highest ball.
    low = rng.int(50000, 99999)
    return {"low_limit": low, "high_limit": 100000}
