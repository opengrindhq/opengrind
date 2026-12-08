def max_sub_array(nums: list[int]) -> int:
    # Wrong on purpose: a negative running total is thrown away and the run starts again from empty.
    best = 0
    current = 0
    for x in nums:
        current += x
        if current < 0:
            current = 0
        best = max(best, current)
    return best
