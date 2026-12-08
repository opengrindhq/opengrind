def max_sum_no_three(nums: list[int]) -> int:
    skip, one, two = 0, float('-inf'), float('-inf')
    for x in nums:
        skip, one, two = max(skip, one, two), skip + x, one + x
    return max(skip, one, two)
