"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50


def random_spread(rng):
    # Fifty distinct values across the whole allowed range, with k in the middle.
    return {"nums": rng.sample(range(-10**8, 10**8 + 1), N), "k": 25}


def dense_small(rng):
    # Many repeats: most groups of 24 hold two equal values, so their power is 0.
    return {"nums": [rng.int(0, 6) for _ in range(N)], "k": 24}


def extremes(rng):
    # Both limit values plus random ones; with k = 2 the total is large enough to need the modulus.
    nums = [-10**8, 10**8] + [rng.int(-10**8, 10**8) for _ in range(N - 2)]
    rng.shuffle(nums)
    return {"nums": nums, "k": 2}
