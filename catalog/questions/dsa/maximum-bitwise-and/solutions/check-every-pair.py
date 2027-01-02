def maximum_bitwise_and(nums: list[int]) -> int:
    best = 0
    for i in range(len(nums) - 1):
        for j in range(i + 1, len(nums)):
            value = nums[i] & nums[j]
            best = max(best, value)
    return best
