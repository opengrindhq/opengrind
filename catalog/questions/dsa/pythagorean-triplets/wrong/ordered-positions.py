def has_pythagorean_triplet(nums: list[int]) -> bool:
    # Wrong on purpose: only tries the largest value at a later position than the two smaller ones.
    n = len(nums)
    for i in range(n):
        for j in range(i + 1, n):
            for k in range(j + 1, n):
                if nums[i] * nums[i] + nums[j] * nums[j] == nums[k] * nums[k]:
                    return True
    return False
