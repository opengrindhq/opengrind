"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50


def shuffled_full(rng):
    # A random permutation of 1 to 50: the 1 and the largest value start anywhere.
    nums = list(range(1, N + 1))
    rng.shuffle(nums)
    return {"nums": nums}


def shuffled_full_again(rng):
    nums = list(range(1, N + 1))
    rng.shuffle(nums)
    return {"nums": nums}


def max_reversed(rng):
    # The longest reversal: the 1 is last and the largest value is first.
    return {"nums": list(range(N, 0, -1))}
