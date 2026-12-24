def min_operations(nums, x):
    total = sum(nums)
    target = total - x
    if target < 0:
        return -1

    best = -1
    left = 0
    window = 0
    for right in range(len(nums)):
        value = nums[right]
        window += value
        # Bug: shrinks once; it should shrink until the window fits.
        if window > target:
            dropped = nums[left]
            window -= dropped
            left += 1
        if window == target:
            best = max(best, right - left + 1)
    return -1 if best < 0 else len(nums) - best
