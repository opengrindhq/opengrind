def has_pythagorean_triplet(nums: list[int]) -> bool:
    # Wrong on purpose: checks whether two values add up to a third, instead of their squares.
    n = len(nums)
    for i in range(n):
        for j in range(i + 1, n):
            for k in range(n):
                if k != i and k != j and nums[i] + nums[j] == nums[k]:
                    return True
    return False
