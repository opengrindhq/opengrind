def has_trailing_zeros(nums):
    total = 0
    for x in nums:
        before = total
        total = before | x
    return total % 2 == 0
