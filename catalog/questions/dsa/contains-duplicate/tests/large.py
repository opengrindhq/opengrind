"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def distinct_wide(rng):
    # One value from each of 100,000 separate bands, so no two values can be equal.
    values = [i * 20_000 - 1_000_000_000 + rng.int(0, 9_999) for i in range(100_000)]
    rng.shuffle(values)
    return {"nums": values}


def one_repeat(rng):
    # Distinct values, then the last one is replaced by a copy of the first.
    values = [i * 20_000 - 1_000_000_000 + rng.int(0, 9_999) for i in range(100_000)]
    rng.shuffle(values)
    values[-1] = values[0]
    return {"nums": values}


def all_zeros(rng):
    return {"nums": [0] * 100_000}
