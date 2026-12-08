"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_full(rng):
    # Values spread over the whole 32-bit range: few runs exist, so the answer stays small.
    return {"nums": [rng.int(-2**31, 2**31 - 1) for _ in range(N)]}


def progression_limits(rng):
    # Evenly spaced from the smallest to the largest 32-bit value, in order: many runs, steps near the limits.
    step = (2**32 - 1) // (N - 1)
    return {"nums": [-2**31 + i * step for i in range(N)]}


def shuffled_steps(rng):
    # An evenly spaced run, shuffled: the same values, no order to exploit.
    nums = [-18000 + 37 * i for i in range(N)]
    rng.shuffle(nums)
    return {"nums": nums}
