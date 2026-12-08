"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_near_top(rng):
    # Large positive values, close to the limit.
    return {"num": rng.int(9_000_000, 10_000_000)}


def random_near_bottom(rng):
    # Large negative values, close to the limit.
    return {"num": rng.int(-10_000_000, -9_000_000)}


def random_any(rng):
    # Any value in range.
    return {"num": rng.int(-10_000_000, 10_000_000)}
