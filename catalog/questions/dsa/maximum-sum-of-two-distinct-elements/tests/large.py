"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_row(rng):
    # Distinct random values across the full range, in random order.
    values = set()
    while len(values) < N:
        values.add(rng.int(-10**9, 10**9))
    nums = sorted(values)
    rng.shuffle(nums)
    return {"nums": nums}


def rising_row(rng):
    # Distinct values rising steadily from near the low limit to near the high limit.
    return {"nums": [-10**9 + i * 20_000 for i in range(N)]}


def extremes_row(rng):
    # Distinct values packed just under the high limit, including the limit itself.
    nums = [10**9 - i for i in range(N)]
    rng.shuffle(nums)
    return {"nums": nums}
