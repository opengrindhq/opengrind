from itertools import permutations


def permute_unique(nums):
    # Wrong on purpose: every ordering is kept, so copies of a value that swap places return the same arrangement twice.
    return [list(p) for p in permutations(nums)]
