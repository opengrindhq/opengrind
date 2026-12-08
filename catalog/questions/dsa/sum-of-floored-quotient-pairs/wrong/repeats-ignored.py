def sum_of_floored_pairs(nums):
    # Wrong on purpose: works on the distinct values only, so a value that appears twice is counted once.
    distinct = sorted(set(nums))
    total = 0
    for a in distinct:
        for b in distinct:
            total += a // b
    return total % (10**9 + 7)
