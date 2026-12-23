def sub_array_ranges(nums):
    n = len(nums)
    total = 0
    for start in range(n):
        low = high = nums[start]
        for end in range(start, n):
            value = nums[end]
            low = min(low, value)
            high = max(high, value)
            gap = high - low
            total += gap
    return total
