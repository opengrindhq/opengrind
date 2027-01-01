def semi_ordered_permutation(nums):
    n = len(nums)
    return nums.index(1) + (n - 1 - nums.index(n)) - 1
