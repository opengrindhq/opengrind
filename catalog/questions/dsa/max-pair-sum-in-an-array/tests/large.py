"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_values(rng):
    # 100 random numbers from 1 to 10,000.
    return {"nums": [rng.int(1, 10_000) for _ in range(100)]}


def small_values(rng):
    # 100 random single digits, so many numbers share a largest digit.
    return {"nums": [rng.int(1, 9) for _ in range(100)]}


def full_row(rng):
    # Every number at the limit: all have largest digit 1, and the best pair is 10,000 plus 10,000.
    return {"nums": [10_000] * 100}
