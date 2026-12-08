def max_sum_with_one_negation(nums: list[int]) -> int:
    keep = nums[0]
    flip = -nums[0]
    best = max(keep, flip)
    for x in nums[1:]:
        keep, flip = max(keep + x, x), max(flip + x, keep - x, -x)
        best = max(best, keep, flip)
    return best
