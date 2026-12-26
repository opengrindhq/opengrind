def maximum_difference(nums: list[int]) -> int:
    best = -1
    n = len(nums)
    for i in range(n):
        for j in range(i + 1, n):
            difference = nums[j] - nums[i]
            if difference > 0:  # nums[i] < nums[j]
                best = max(best, difference)
    return best
