def max_product_difference(nums: list[int]) -> int:
    # Wrong on purpose: the smaller pair is read from the front of the list instead of the smallest values.
    top = sorted(nums)[-2:]
    return top[0] * top[1] - nums[0] * nums[1]
