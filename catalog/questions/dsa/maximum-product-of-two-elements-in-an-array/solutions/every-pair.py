def max_product(nums: list[int]) -> int:
    best = 0
    for i in range(len(nums)):
        for j in range(i + 1, len(nums)):
            best = max(best, (nums[i] - 1) * (nums[j] - 1))
    return best
