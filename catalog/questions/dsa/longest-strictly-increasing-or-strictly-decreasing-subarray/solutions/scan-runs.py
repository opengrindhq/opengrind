def longest_monotonic_subarray(nums: list[int]) -> int:
    best = 1
    rising = falling = 1  # lengths of the stretches that end at the current entry
    for i in range(1, len(nums)):
        if nums[i] > nums[i - 1]:
            rising, falling = rising + 1, 1
        elif nums[i] < nums[i - 1]:
            rising, falling = 1, falling + 1
        else:
            rising = falling = 1
        best = max(best, rising, falling)
    return best
