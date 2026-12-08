def min_operations(nums, x):
    # Bug: always takes the smaller end, without looking at what it leaves behind.
    left, right = 0, len(nums) - 1
    ops = 0
    while x > 0 and left <= right:
        if nums[left] <= nums[right]:
            x -= nums[left]
            left += 1
        else:
            x -= nums[right]
            right -= 1
        ops += 1
    return ops if x == 0 else -1
