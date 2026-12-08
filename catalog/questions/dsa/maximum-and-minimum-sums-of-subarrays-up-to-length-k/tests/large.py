"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def big_random(rng):
    # Random values across the full allowed range, with a random length limit.
    nums = [rng.int(-(10**6), 10**6) for _ in range(80000)]
    return {"nums": nums, "k": rng.int(20000, 60000)}


def big_equal(rng):
    # Every value at the top of the range, with the length limit at the whole array.
    return {"nums": [10**6] * 80000, "k": 80000}


def big_wave(rng):
    # Alternating extremes with a random length limit.
    nums = [10**6 if i % 2 == 0 else -(10**6) for i in range(80000)]
    return {"nums": nums, "k": rng.int(20000, 40000)}
