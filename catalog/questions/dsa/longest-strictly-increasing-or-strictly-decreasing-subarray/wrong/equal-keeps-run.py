def longest_monotonic_subarray(nums: list[int]) -> int:
    # Wrong on purpose: an equal neighbour is counted as part of a climb.
    best = 1
    climb = drop = 1
    for i in range(1, len(nums)):
        before, now = nums[i - 1], nums[i]
        if now >= before:
            climb += 1
            drop = 1
        elif now < before:
            drop += 1
            climb = 1
        best = max(best, climb, drop)
    return best
