def max_sum_no_three(nums: list[int]) -> int:
    # The best sum for each run at the end: no run, a run of one, a run of two.
    skip, one, two = 0, float('-inf'), float('-inf')
    for x in nums:
        new_skip = max(skip, one, two)
        new_one = skip + x
        new_two = one + x
        skip, one, two = new_skip, new_one, new_two
    return max(skip, one, two)
