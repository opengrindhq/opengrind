def sum_of_unique(nums: list[int]) -> int:
    total = 0
    for i, value in enumerate(nums):
        repeated = False
        for j in range(len(nums)):
            if j != i and nums[j] == value:
                repeated = True  # one other copy is enough
                break
        if not repeated:
            total += value
    return total
