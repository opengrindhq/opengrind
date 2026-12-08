"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_counts(rng):
    # Every count is random and below 3,000,000, so the 256 counts add up to under 10^9. One count is
    # raised to 3,900,000, which makes the mode unique.
    count = [rng.int(0, 3000000) for _ in range(256)]
    count[rng.int(0, 255)] = 3900000
    return {"count": count}


def one_huge_value(rng):
    # Two values hold almost the whole sample: the total is 999,999,999, the largest the limits allow.
    count = [0] * 256
    count[rng.int(0, 254)] = 499999999
    count[255] = 500000000
    return {"count": count}


def even_sample(rng):
    # Every count is even, so the sample has an even size. The peak is above every other count, so the mode is unique.
    count = [2 * rng.int(0, 1950000) for _ in range(256)]
    count[rng.int(0, 255)] = 3900002
    return {"count": count}
