def min_remaining_length(nums: list[int]) -> int:
    # Wrong on purpose: one left-to-right scan that never looks back after a deletion.
    kept = 0
    i = 0
    n = len(nums)
    while i < n:
        first = nums[i]
        if i + 2 < n and 2 * nums[i + 1] == first + nums[i + 2]:
            i += 3
        else:
            kept += 1
            i += 1
    return kept
