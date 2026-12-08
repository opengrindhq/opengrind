def longest_monotonic_subarray(nums: list[int]) -> int:
    # Wrong on purpose: an equal neighbour is counted as part of a climb.
    best = 1
    rising = falling = 1
    for i in range(1, len(nums)):
        if nums[i] >= nums[i - 1]:
            rising += 1
            falling = 1
        elif nums[i] < nums[i - 1]:
            falling += 1
            rising = 1
        best = max(best, rising, falling)
    return best
