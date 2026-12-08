"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_digits(rng):
    # Ten digits, the largest length allowed.
    return {"num": "".join(str(rng.int(0, 9)) for _ in range(10))}


def zero_heavy(rng):
    # Ten digits drawn from 0 to 2, so zeros and repeats are common.
    return {"num": "".join(str(rng.int(0, 2)) for _ in range(10))}
