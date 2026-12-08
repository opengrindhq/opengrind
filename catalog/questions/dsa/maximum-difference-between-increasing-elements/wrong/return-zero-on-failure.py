def maximum_difference(nums: list[int]) -> int:
    # Wrong: initializes best to 0 and returns 0 instead of -1 when no increasing pair exists
    min_val = nums[0]
    best = 0
    for x in nums[1:]:
        if x > min_val:
            best = max(best, x - min_val)
        else:
            min_val = x
    return best
