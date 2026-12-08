def sum_of_unique(nums: list[int]) -> int:
    total = 0
    for i, value in enumerate(nums):
        repeated = any(nums[j] == value for j in range(len(nums)) if j != i)
        if not repeated:
            total += value
    return total
