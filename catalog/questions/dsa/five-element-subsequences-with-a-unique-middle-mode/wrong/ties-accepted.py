from collections import Counter
from itertools import combinations

MOD = 10**9 + 7


def subsequences_with_middle_mode(nums: list[int]) -> int:
    # Wrong on purpose: a middle value that ties for the top count is accepted as a mode.
    total = 0
    for picks in combinations(range(len(nums)), 5):
        seq = [nums[p] for p in picks]
        counts = Counter(seq)
        if counts[seq[2]] == max(counts.values()):
            total += 1
    return total % MOD
