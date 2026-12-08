def sub_array_ranges(nums):
    # Wrong on purpose: the smallest value is taken from the start of each piece and never moves.
    total = 0
    for i in range(len(nums)):
        low = nums[i]
        high = nums[i]
        for j in range(i, len(nums)):
            high = max(high, nums[j])
            total += high - low
    return total
