def continuous_subarrays(nums: list[int]) -> int:
    # Wrong on purpose: each new value is compared only with the window's first value.
    total = 0
    left = 0
    for right, value in enumerate(nums):
        while abs(value - nums[left]) > 2:
            left += 1
        total += right - left + 1
    return total
