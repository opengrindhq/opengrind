"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LARGEST_N = 2147483647


def pick_random(rng):
    n = rng.int(10**6, LARGEST_N)
    return {"n": n, "pick": rng.int(1, n)}
