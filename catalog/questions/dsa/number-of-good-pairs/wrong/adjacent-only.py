def num_identical_pairs(nums):
    # Wrong on purpose: only neighbouring positions are compared.
    pairs = 0
    for i in range(len(nums) - 1):
        if nums[i] == nums[i + 1]:
            pairs += 1
    return pairs
