def count_fair_pairs(nums, lower, upper):
    # Wrong on purpose: the lower bound is never checked.
    total = 0
    for i in range(len(nums)):
        for j in range(i + 1, len(nums)):
            if nums[i] + nums[j] <= upper:
                total += 1
    return total
