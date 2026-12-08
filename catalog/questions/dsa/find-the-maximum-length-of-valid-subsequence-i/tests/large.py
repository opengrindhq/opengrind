"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LENGTH = 200_000
MAX_VALUE = 10_000_000


def random_values(rng):
    return {"nums": [rng.int(1, MAX_VALUE) for _ in range(LENGTH)]}


def alternating_large(rng):
    # The parity flips at every position, so the whole array is good.
    return {"nums": [2 * rng.int(1, 4_999_999) + (i % 2) for i in range(LENGTH)]}


def mostly_even(rng):
    # Even numbers with a dozen odd ones mixed in, so the even run wins.
    nums = [2 * rng.int(1, 4_999_999) for _ in range(LENGTH)]
    for _ in range(12):
        nums[rng.int(0, LENGTH - 1)] += 1
    return {"nums": nums}
