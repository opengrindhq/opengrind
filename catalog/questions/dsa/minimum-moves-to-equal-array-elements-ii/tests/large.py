"""Generators for the large tests, at the constraint limit of 100,000 numbers. Each takes the harness's seeded `rng`
and returns the arguments by name. The expected answers are computed by the build, never written here."""

N = 100_000
LOW, HIGH = -10**9, 10**9


def big_random(rng):
    return {"nums": [rng.int(LOW, HIGH) for _ in range(N)]}


def big_ascending(rng):
    # Evenly spaced across the whole range, so the middle value sits well away from either end.
    return {"nums": [LOW + 20_000 * i for i in range(N)]}


def big_two_clusters(rng):
    # Half the numbers at each end of the range, so the answer is about 10^14.
    nums = [LOW] * (N // 2) + [HIGH] * (N // 2)
    rng.shuffle(nums)
    return {"nums": nums}
