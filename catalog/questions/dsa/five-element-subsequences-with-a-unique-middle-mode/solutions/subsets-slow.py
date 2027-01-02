from collections import Counter
from itertools import combinations

MOD = 10**9 + 7


def subsequences_with_middle_mode(nums: list[int]) -> int:
    total = 0
    # Look at every choice of five positions and check its counts.
    for picks in combinations(range(len(nums)), 5):
        five = [nums[p] for p in picks]
        middle = five[2]
        counts = Counter(five)
        copies = counts[middle]
        # The highest count among the other values.
        rival = max((c for v, c in counts.items() if v != middle), default=0)
        if copies > rival:
            total += 1
    return total % MOD
