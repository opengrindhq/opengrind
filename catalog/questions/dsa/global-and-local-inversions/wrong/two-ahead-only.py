def is_ideal_permutation(nums):
    # Wrong on purpose: compares each value only with the one two places ahead.
    for i in range(len(nums) - 2):
        if nums[i] > nums[i + 2]:
            return False
    return True
