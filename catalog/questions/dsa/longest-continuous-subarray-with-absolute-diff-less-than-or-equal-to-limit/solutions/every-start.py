def longest_subarray(nums: list[int], limit: int) -> int:
    best = 0
    for start in range(len(nums)):
        low = high = nums[start]
        length = 0  # the longest run from this start that fits
        for end in range(start, len(nums)):
            low = min(low, nums[end])
            high = max(high, nums[end])
            spread = high - low
            if spread > limit:
                break  # every longer run holds these two values too
            length = end - start + 1
        best = max(best, length)
    return best
