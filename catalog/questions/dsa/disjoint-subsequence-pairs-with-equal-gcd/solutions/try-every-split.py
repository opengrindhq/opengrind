from itertools import product
from math import gcd

MOD = 1_000_000_007


def subsequence_pair_count(nums):
    total = 0
    # Each position is left out (0), goes to the first side (1) or goes to the second side (2).
    for choice in product((0, 1, 2), repeat=len(nums)):
        # The GCD of each side. The GCD of no numbers is 0, so 0 is an empty side.
        first = gcd(*(x for x, c in zip(nums, choice) if c == 1))
        second = gcd(*(x for x, c in zip(nums, choice) if c == 2))
        if first == second and first > 0:
            total += 1
    return total % MOD
