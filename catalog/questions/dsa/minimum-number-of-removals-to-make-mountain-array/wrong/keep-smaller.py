def minimum_mountain_removals(nums: list[int]) -> int:
    # Wrong on purpose: keeps every smaller value on both sides of a top, without checking that they form slopes.
    n = len(nums)
    best_kept = 0
    for top in range(1, n - 1):
        left = sum(1 for j in range(top) if nums[j] < nums[top])
        right = sum(1 for j in range(top + 1, n) if nums[j] < nums[top])
        if left and right:
            best_kept = max(best_kept, left + right + 1)
    return n - best_kept
