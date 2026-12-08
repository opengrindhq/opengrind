"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def big_random(rng):
    return {"nums": [rng.int(-1000000000, 1000000000) for _ in range(100000)], "k": 49999}


def big_sorted(rng):
    # Values rise steadily from the lower limit (-10^9) in steps of 2000, ending at -800,002,000.
    return {"nums": [i * 2000 - 1000000000 for i in range(100000)], "k": 60000}


def big_extremes(rng):
    # Only the two value limits appear, so many values repeat.
    nums = [1000000000 if rng.int(0, 1) else -1000000000 for _ in range(100000)]
    return {"nums": nums, "k": rng.int(1, 100000)}
