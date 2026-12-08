def sum_of_floored_pairs(nums):
    total = 0
    for a in nums:
        for b in nums:
            total += a // b
    return total % (10**9 + 7)
