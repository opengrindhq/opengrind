def is_good(nums):
    # Wrong on purpose: the expected list forgets the second copy of n.
    n = max(nums)
    return sorted(nums) == list(range(1, n)) + [n]
