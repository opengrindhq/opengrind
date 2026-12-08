"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _rotate(values, pivot):
    return values[pivot:] + values[:pivot]


def lone_low(rng):
    # One zero hidden among 4,999 ones. Sorted it is 0, 1, 1, ...; rotated, the zero sits in the middle.
    return {"nums": [1] * 2499 + [0] + [1] * 2500, "target": 0}


def random_hit(rng):
    values = sorted(rng.int(-10_000, 10_000) for _ in range(5000))
    nums = _rotate(values, rng.int(0, 4999))
    return {"nums": nums, "target": nums[rng.int(0, 4999)]}


def random_miss(rng):
    values = sorted(2 * rng.int(-5_000, 5_000) for _ in range(5000))
    nums = _rotate(values, rng.int(0, 4999))
    return {"nums": nums, "target": 2 * rng.int(-4_999, 4_999) + 1}
