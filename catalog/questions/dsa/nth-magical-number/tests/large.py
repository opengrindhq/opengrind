"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def dense_large(rng):
    # Multiples of 2 or 3 cover most of the number line, so n near the limit means a long walk.
    return {"n": rng.int(900_000_000, 1_000_000_000), "a": 2, "b": 3}


def random_pair_large(rng):
    # Two random divisors anywhere in range, with n at the limit.
    return {"n": rng.int(900_000_000, 1_000_000_000), "a": rng.int(2, 40_000), "b": rng.int(2, 40_000)}
