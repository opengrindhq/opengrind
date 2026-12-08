"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    # Values scattered across the whole range, so most of them appear only once or twice.
    return {"nums": [rng.int(1, 10**9) for _ in range(N)]}


def one_spike(rng):
    # One slot differs from a long run of the largest value, so the run needs a single spike filled.
    nums = [10**9] * N
    nums[77_777] = 1
    return {"nums": nums}


def few_colours(rng):
    # Three values laid out in short runs around the circle.
    palette = [rng.int(1, 10**9) for _ in range(3)]
    nums = []
    while len(nums) < N:
        value = palette[rng.int(0, 2)]
        nums.extend([value] * rng.int(1, 40))
    return {"nums": nums[:N]}
