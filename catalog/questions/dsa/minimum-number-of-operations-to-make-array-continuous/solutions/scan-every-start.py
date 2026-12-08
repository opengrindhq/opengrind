def min_operations(nums: list[int]) -> int:
    n = len(nums)
    best = 0
    # Try each value as the smallest entry kept, and count every entry that fits in the run from there.
    for low in set(nums):
        high = low + n - 1
        kept = len({v for v in nums if low <= v <= high})
        best = max(best, kept)
    return n - best
