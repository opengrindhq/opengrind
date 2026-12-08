"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def all_equal_long(rng):
    return {"arr": [7] * 50000}


def small_values_long(rng):
    return {"arr": [rng.int(0, 99) for _ in range(50000)]}


def rising_long(rng):
    # Distinct and increasing, spaced 4,000 apart from -10^8 up to just under 10^8.
    return {"arr": [-100000000 + 4000 * i for i in range(50000)]}


def full_range_long(rng):
    arr = [rng.int(-100000000, 100000000) for _ in range(50000)]
    arr[0] = -100000000
    arr[-1] = 100000000
    return {"arr": arr}
