"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_small(rng):
    return {"num": rng.int(10, 999)}


def random_nine(rng):
    # Nine digits, no leading zero: a first digit from 1 to 9, then eight more digits from 0 to 9.
    first = rng.int(1, 9)
    rest = 0
    for _ in range(8):
        rest = rest * 10 + rng.int(0, 9)
    return {"num": first * 10**8 + rest}


def random_wide(rng):
    return {"num": rng.int(10, 10**9)}
