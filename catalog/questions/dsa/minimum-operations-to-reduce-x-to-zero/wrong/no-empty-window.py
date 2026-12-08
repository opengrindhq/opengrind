def min_operations(nums, x):
    target = sum(nums) - x
    if target < 0:
        return -1

    best = -1
    left = 0
    window = 0
    for right in range(len(nums)):
        window += nums[right]
        while window > target:
            window -= nums[left]
            left += 1
        # Bug: an empty block never counts, so taking every value is never found.
        if window == target and right >= left:
            best = max(best, right - left + 1)
    return -1 if best < 0 else len(nums) - best
