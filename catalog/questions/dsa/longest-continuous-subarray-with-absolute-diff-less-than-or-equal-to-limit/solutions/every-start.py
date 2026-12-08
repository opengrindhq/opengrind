def longest_subarray(nums: list[int], limit: int) -> int:
    best = 0
    for start in range(len(nums)):
        low = high = nums[start]
        for end in range(start, len(nums)):
            low = min(low, nums[end])
            high = max(high, nums[end])
            if high - low > limit:
                break
            best = max(best, end - start + 1)
    return best
