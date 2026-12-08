"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LENGTH = 12
BIG_SQUARE = 999_950_884  # 31622 times 31622


def random_small_values(rng):
    # A fixed mix of 12 small values with many square pairs, in random order, so the answer is not zero.
    nums = [0, 2, 4, 5, 5, 7, 9, 9, 11, 16, 16, 20]
    rng.shuffle(nums)
    return {"nums": nums}


def zeros_and_big(rng):
    zeros = rng.int(6, 8)
    nums = [0] * zeros + [BIG_SQUARE] * (LENGTH - zeros)
    rng.shuffle(nums)
    return {"nums": nums}
