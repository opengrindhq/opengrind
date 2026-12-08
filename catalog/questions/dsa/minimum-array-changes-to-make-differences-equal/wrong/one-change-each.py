def min_changes(nums: list[int], k: int) -> int:
    # Wrong on purpose: counts every pair that is not already at the target gap as fixed by one change,
    # so a pair too far from the target is charged 1 instead of 2.
    n = len(nums)
    pairs = n // 2
    gap_count = [0] * (k + 1)
    for i in range(pairs):
        gap_count[abs(nums[i] - nums[n - 1 - i])] += 1
    return min(pairs - gap_count[x] for x in range(k + 1))
