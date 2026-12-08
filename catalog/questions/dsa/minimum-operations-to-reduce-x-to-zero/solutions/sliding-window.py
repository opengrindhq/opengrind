def min_operations(nums, x):
    # The kept block must add up to this; everything taken off the ends adds up to x.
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
        if window == target:
            best = max(best, right - left + 1)
    return -1 if best < 0 else len(nums) - best
