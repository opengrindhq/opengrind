def increasing_triplet(nums: list[int]) -> bool:
    n = len(nums)
    for j in range(1, n - 1):
        smaller_before = any(nums[i] < nums[j] for i in range(j))
        larger_after = any(nums[k] > nums[j] for k in range(j + 1, n))
        if smaller_before and larger_after:
            return True
    return False
