"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def sevens_odd_count(rng):
    # Every value is a multiple of 7 and 7 itself appears an odd number of times, so no move leaves a remainder.
    values = [7] * 30001 + [7 * rng.int(2, 142857142) for _ in range(69999)]
    rng.shuffle(values)
    return {"nums": values}


def one_odd_value(rng):
    # Every value is even except one odd value, and an odd value can never be a multiple of an even one.
    values = [2 * rng.int(1, 500000000) for _ in range(99999)] + [999999999]
    rng.shuffle(values)
    return {"nums": values}


def all_at_limit(rng):
    # 100,000 copies of the largest allowed value.
    return {"nums": [1000000000] * 100000}
