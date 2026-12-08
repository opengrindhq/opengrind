def increasing_triplet(nums: list[int]) -> bool:
    n = len(nums)
    for j in range(1, n - 1):
        if any(nums[i] < nums[j] for i in range(j)) and any(nums[k] > nums[j] for k in range(j + 1, n)):
            return True
    return False
