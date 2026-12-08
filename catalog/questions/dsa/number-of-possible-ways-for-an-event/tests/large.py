"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def big_random(rng):
    # Performers and stages both near the top of their range, with any score limit.
    return {"n": rng.int(900, 1000), "x": rng.int(500, 1000), "y": rng.int(1, 1000)}


def max_all(rng):
    # Every value at its limit.
    return {"n": 1000, "x": 1000, "y": 1000}
