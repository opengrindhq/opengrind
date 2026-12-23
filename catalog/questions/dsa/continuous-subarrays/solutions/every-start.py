def continuous_subarrays(nums: list[int]) -> int:
    total = 0
    for start in range(len(nums)):
        low = high = nums[start]
        count = 0  # the runs from this start that count
        for end in range(start, len(nums)):
            low = min(low, nums[end])
            high = max(high, nums[end])
            span = high - low
            if span > 2:
                break  # every longer run holds these two values too
            count += 1
        total += count
    return total
