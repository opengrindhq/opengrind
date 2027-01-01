def has_trailing_zeros(nums):
    evens = 0
    for x in nums:
        last = x % 2
        if last == 0:
            evens += 1
    return evens >= 2
