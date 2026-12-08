"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_values(rng):
    return {"nums": [rng.int(1, N) for _ in range(N)]}


def odd_values(rng):
    # Every value is odd, so neighbours in sorted order are usually 2 apart: a gap in every subarray.
    return {"nums": [2 * rng.int(0, N // 2 - 1) + 1 for _ in range(N)]}


def mostly_top(rng):
    # Every value is the largest allowed except one value of 1, placed at a random position.
    nums = [N] * N
    nums[rng.int(0, N - 1)] = 1
    return {"nums": nums}
