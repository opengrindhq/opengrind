"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""


def big_random(rng):
    return {"m": rng.int(15, 20), "k": rng.int(5, 15), "nums": [rng.int(0, 10 ** 9) for _ in range(30)]}


def big_all_max(rng):
    # Every value at the limit and one set bit wanted: the answer is large.
    return {"m": 20, "k": 1, "nums": [10 ** 9] * 30}


def big_ramp(rng):
    # Values climb in even steps, with the longest sequence and a middle-sized k.
    return {"m": 20, "k": 12, "nums": [i * 3_000_000 + 1 for i in range(30)]}
