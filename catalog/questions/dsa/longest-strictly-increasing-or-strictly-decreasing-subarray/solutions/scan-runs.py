def longest_monotonic_subarray(nums: list[int]) -> int:
    best = 1
    climb = drop = 1  # lengths of the steady climb and steady drop that end at the current value
    for i in range(1, len(nums)):
        before, now = nums[i - 1], nums[i]
        if now > before:
            climb, drop = climb + 1, 1
        elif now < before:
            climb, drop = 1, drop + 1
        else:
            climb = drop = 1
        best = max(best, climb, drop)
    return best
