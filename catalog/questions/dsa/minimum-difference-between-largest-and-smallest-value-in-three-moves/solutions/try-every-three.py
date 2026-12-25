from itertools import combinations


def min_difference(nums):
    n = len(nums)
    if n <= 3:
        return 0  # every value can be changed
    best = max(nums) - min(nums)
    for changed in combinations(range(n), 3):
        kept = [i for i in range(n) if i not in changed]
        low = min(nums[i] for i in kept)
        high = max(nums[i] for i in kept)
        gap = high - low
        best = min(best, gap)
    return best
