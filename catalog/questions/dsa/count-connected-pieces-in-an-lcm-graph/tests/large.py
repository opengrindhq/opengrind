"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 200_000


def random_values(rng):
    # Distinct values spread over the whole range; only a few fall under the threshold.
    return {"nums": rng.sample(range(1, 10**9 + 1), 100_000), "threshold": LIMIT}


def dense_small_values(rng):
    # Every value fits under the threshold, so the groups come from many shared multiples.
    return {"nums": rng.sample(range(1, LIMIT + 1), 100_000), "threshold": LIMIT}


def mixed_values(rng):
    # Half small values that can join, half large values that stand alone.
    small = rng.sample(range(1, LIMIT + 1), 50_000)
    large = rng.sample(range(LIMIT + 1, 10**9 + 1), 50_000)
    nums = small + large
    rng.shuffle(nums)
    return {"nums": nums, "threshold": LIMIT}
