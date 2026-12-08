"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected answers are computed by the build, never written here."""

BOUND = 1_000_000


def big_base_two(rng):
    return {"x": 2, "y": rng.int(2, 100), "bound": BOUND}


def small_bases(rng):
    return {"x": rng.int(2, 5), "y": rng.int(2, 100), "bound": BOUND}
