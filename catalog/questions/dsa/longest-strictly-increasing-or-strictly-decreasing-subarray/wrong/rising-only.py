def longest_monotonic_subarray(nums: list[int]) -> int:
    # Wrong on purpose: only steady climbs are measured.
    best = 1
    run = 1
    for i in range(1, len(nums)):
        if nums[i] > nums[i - 1]:
            run += 1
        else:
            run = 1
        best = max(best, run)
    return best
