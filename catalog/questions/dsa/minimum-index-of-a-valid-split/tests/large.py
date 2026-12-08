"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def late_split(rng):
    # The dominant value fills the last 50,001 places, so the only valid cut is at the very end.
    others = [rng.int(1, 999_999_999) for _ in range(N - 50_001)]
    return {"nums": others + [10**9] * 50_001}


def alternating_none(rng):
    # The dominant value takes every even place and 1 takes the odd ones, so no cut leaves it dominant on both sides.
    x = rng.int(2, 10**9)
    return {"nums": [x if i % 2 == 0 else 1 for i in range(99_999)]}


def random_dominant(rng):
    x = rng.int(1, 10**9)
    k = rng.int(50_001, 70_000)
    nums = [x] * k + [rng.int(1, 10**9) for _ in range(N - k)]
    rng.shuffle(nums)
    return {"nums": nums}


def all_equal(rng):
    return {"nums": [10**9] * N}
