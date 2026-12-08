from collections import Counter
from itertools import combinations

MOD = 10**9 + 7


def subsequences_with_middle_mode(nums: list[int]) -> int:
    # The obvious version: look at every five-position subsequence and check its counts.
    total = 0
    for picks in combinations(range(len(nums)), 5):
        seq = [nums[p] for p in picks]
        counts = Counter(seq)
        top = max(counts.values())
        if counts[seq[2]] == top and sum(1 for c in counts.values() if c == top) == 1:
            total += 1
    return total % MOD
