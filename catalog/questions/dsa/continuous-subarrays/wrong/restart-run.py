def continuous_subarrays(nums: list[int]) -> int:
    # Wrong on purpose: when the run breaks, counting restarts at the new value and forgets the shorter runs.
    total = 0
    start = 0
    for i in range(len(nums)):
        window = nums[start:i + 1]
        if max(window) - min(window) > 2:
            start = i
        total += i - start + 1
    return total
