"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def runs_random(rng):
    # Random runs of consecutive values, merged and sorted, then cut to N numbers.
    nums = []
    while len(nums) < N:
        length = rng.int(3, 8)
        start = rng.int(-1000, 1000 - length + 1)
        nums.extend(range(start, start + length))
    return {"nums": sorted(nums[:N])}


def all_seven(rng):
    # Every number is the same, so each one starts a new run and the open runs pile up.
    return {"nums": [7] * N}


def four_each(rng):
    # Every value from -1000 to 1000 four times, then random extras, all sorted.
    nums = [v for v in range(-1000, 1001) for _ in range(4)]
    nums += [rng.int(-1000, 1000) for _ in range(N - len(nums))]
    return {"nums": sorted(nums)}
