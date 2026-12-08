def maximum_difference(nums: list[int]) -> int:
    min_val = nums[0]
    best = -1
    for x in nums[1:]:
        if x > min_val:
            best = max(best, x - min_val)
        else:
            min_val = x
    return best
