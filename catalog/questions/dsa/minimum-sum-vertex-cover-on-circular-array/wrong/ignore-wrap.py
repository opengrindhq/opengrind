def min_cover_sum(nums: list[int]) -> int:
    # Wrong on purpose: treats the array as a straight line, ignoring the pair of last and first.
    c, u = nums[0], 0
    for v in nums[1:]:
        c, u = min(c, u) + v, c
    return min(c, u)
