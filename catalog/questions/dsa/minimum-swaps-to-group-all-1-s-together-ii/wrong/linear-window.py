def min_swaps(nums: list[int]) -> int:
    # Wrong on purpose: only runs that stay inside the array are checked, so a group that wraps round the end is missed.
    ones = sum(nums)
    if ones == 0:
        return 0
    inside = sum(nums[:ones])
    best = inside
    for start in range(1, len(nums) - ones + 1):
        end = start + ones - 1
        inside += nums[end] - nums[start - 1]
        best = max(best, inside)
    return ones - best
