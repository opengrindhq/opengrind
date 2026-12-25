def longest_monotonic_subarray(nums: list[int]) -> int:
    # Wrong on purpose: only steady climbs are measured.
    best = 1
    climb = 1
    for i in range(1, len(nums)):
        if nums[i] > nums[i - 1]:
            climb += 1
        else:
            climb = 1
        best = max(best, climb)
    return best
