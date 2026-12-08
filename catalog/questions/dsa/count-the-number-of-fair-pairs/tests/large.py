"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def large_random(rng):
    nums = [rng.int(-10**9, 10**9) for _ in range(N)]
    lower = rng.int(-10**9, 0)
    upper = rng.int(lower, 10**9)
    return {"nums": nums, "lower": lower, "upper": upper}


def large_all_equal(rng):
    # Every pair sums to 10^9, which is both bounds, so all 4,999,950,000 pairs count.
    return {"nums": [5 * 10**8] * N, "lower": 10**9, "upper": 10**9}


def large_spread(rng):
    # Values climb in steps of 20,000 from -10^9, then get shuffled, so the pair sums spread over the range.
    nums = [-10**9 + i * 20_000 for i in range(N)]
    rng.shuffle(nums)
    return {"nums": nums, "lower": -10**8, "upper": 10**8}
