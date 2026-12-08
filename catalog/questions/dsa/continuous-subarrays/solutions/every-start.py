def continuous_subarrays(nums: list[int]) -> int:
    total = 0
    for start in range(len(nums)):
        low = high = nums[start]
        for end in range(start, len(nums)):
            low = min(low, nums[end])
            high = max(high, nums[end])
            if high - low > 2:
                break
            total += 1
    return total
