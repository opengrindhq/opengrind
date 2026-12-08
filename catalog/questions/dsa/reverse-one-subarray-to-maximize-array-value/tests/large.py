"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def small_random(rng):
    n = rng.int(2, 12)
    return {"nums": [rng.int(-20, 20) for _ in range(n)]}


def random_full(rng):
    # Values from the whole allowed range, at the largest length.
    return {"nums": [rng.int(-100000, 100000) for _ in range(30000)]}


def alternating_extremes(rng):
    # Neighbours swing between the two limits, so every gap is close to 200,000.
    nums = []
    for i in range(30000):
        if i % 2 == 0:
            nums.append(100000 - rng.int(0, 5))
        else:
            nums.append(-100000 + rng.int(0, 5))
    return {"nums": nums}


def sorted_large(rng):
    return {"nums": sorted(rng.int(-100000, 100000) for _ in range(30000))}
