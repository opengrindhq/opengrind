"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def base_two_full(rng):
    # The smallest base, with the largest count: the answer runs past the ten-digit mark.
    return {"k": 2, "n": 30}


def base_nine_full(rng):
    # The largest base with the largest count.
    return {"k": 9, "n": 30}


def base_random_full(rng):
    # A middle base, picked by the seed, with the largest count.
    return {"k": rng.int(3, 8), "n": 30}
