"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
The array is sorted, every value appears twice except one value that appears three times."""

PAIRS = 49998


def random_triple_position(rng):
    triple = rng.int(0, 49998)
    nums = []
    value = rng.int(-1000000000, -999990000)
    for group in range(49999):
        value += rng.int(1, 20000)
        nums.extend([value] * (3 if group == triple else 2))
    return {"nums": nums}


def triple_first(rng):
    nums = []
    value = rng.int(-1000000000, -999990000)
    for group in range(49999):
        value += rng.int(1, 20000)
        nums.extend([value] * (3 if group == 0 else 2))
    return {"nums": nums}


def triple_last(rng):
    nums = []
    value = rng.int(-1000000000, -999990000)
    for group in range(49999):
        value += rng.int(1, 20000)
        nums.extend([value] * (3 if group == 49998 else 2))
    return {"nums": nums}
