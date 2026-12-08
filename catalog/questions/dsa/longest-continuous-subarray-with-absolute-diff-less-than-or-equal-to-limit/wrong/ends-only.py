def longest_subarray(nums: list[int], limit: int) -> int:
    # Wrong on purpose: compares only the two ends of the run, never every value inside it.
    left = 0
    best = 0
    for right in range(len(nums)):
        while left < right and abs(nums[right] - nums[left]) > limit:
            left += 1
        best = max(best, right - left + 1)
    return best
