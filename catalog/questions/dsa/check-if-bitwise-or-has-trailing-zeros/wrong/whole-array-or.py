def has_trailing_zeros(nums):
    total = 0
    for x in nums:
        total |= x
    return total % 2 == 0
