def min_operations(nums, x):
    total = sum(nums)
    target = total - x  # what stays must add up to this
    if target < 0:
        return -1

    best = -1
    left = 0
    window = 0  # the sum of nums[left..right]
    for right in range(len(nums)):
        value = nums[right]
        window += value
        while window > target:
            dropped = nums[left]
            window -= dropped
            left += 1
        if window == target:
            length = right - left + 1
            best = max(best, length)
    return -1 if best < 0 else len(nums) - best
