"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def long_random(rng):
    # Fifty values across the whole range. The first one is the largest, so at least one value meets k.
    nums = [rng.int(1, 1000000000) for _ in range(50)]
    nums[0] = 1000000000
    return {"nums": nums, "k": rng.int(1, 1000000000)}


def huge_threshold(rng):
    # Forty-nine values below the threshold and one at the top of the range, which is the only value that stays.
    nums = [rng.int(1, 999999999) for _ in range(49)] + [1000000000]
    return {"nums": nums, "k": 1000000000}
