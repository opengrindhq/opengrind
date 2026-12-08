def has_trailing_zeros(nums):
    evens = 0
    for x in nums:
        if x % 2 == 0:
            evens += 1
    return evens >= 2
