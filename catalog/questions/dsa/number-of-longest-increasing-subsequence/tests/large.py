"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 2000


def small_values(rng):
    # Values from a small range make many ties, but the answer still fits a 32-bit integer.
    return {"nums": [rng.int(1, 300) for _ in range(N)]}


def nudged_ramp(rng):
    # A rising run with a few neighbours swapped: the longest run is almost the whole list.
    nums = [i * 500 - 500_000 for i in range(N)]
    for _ in range(20):
        i = rng.int(0, N - 2)
        nums[i], nums[i + 1] = nums[i + 1], nums[i]
    return {"nums": nums}
