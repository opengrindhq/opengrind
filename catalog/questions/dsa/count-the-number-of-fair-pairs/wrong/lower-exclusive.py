def count_fair_pairs(nums, lower, upper):
    # Wrong on purpose: a sum equal to lower is treated as too small.
    total = 0
    for i in range(len(nums)):
        for j in range(i + 1, len(nums)):
            if lower < nums[i] + nums[j] <= upper:
                total += 1
    return total
