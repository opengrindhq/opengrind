def min_swaps(nums: list[int]) -> int:
    n = len(nums)
    ones = sum(nums)
    if ones == 0:
        return 0
    inside = sum(nums[:ones])
    best = inside
    for start in range(1, n):
        # The window moves one step: the position before its start leaves, and the next one joins.
        inside += nums[(start + ones - 1) % n] - nums[start - 1]
        best = max(best, inside)
    return ones - best
