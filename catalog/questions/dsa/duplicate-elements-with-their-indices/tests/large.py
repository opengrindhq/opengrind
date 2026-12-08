"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_mix(rng):
    return {"nums": [rng.int(-1000, 1000) for _ in range(N)]}


def distinct_row(rng):
    # 7919 shares no factor with 1000003, so these 100,000 values are all different.
    nums = [(i * 7919) % 1000003 for i in range(N)]
    rng.shuffle(nums)
    return {"nums": nums}


def extreme_row(rng):
    # Alternating limits: two values, each appearing 50,000 times.
    return {"nums": [10**9 if i % 2 == 0 else -10**9 for i in range(N)]}


def pair_row(rng):
    # Each value from 0 to 49,999 appears exactly twice, shuffled.
    nums = [i % 50000 for i in range(N)]
    rng.shuffle(nums)
    return {"nums": nums}
