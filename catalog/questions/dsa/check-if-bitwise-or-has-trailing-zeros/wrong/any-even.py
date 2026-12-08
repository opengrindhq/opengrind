def has_trailing_zeros(nums):
    return any(x % 2 == 0 for x in nums)
