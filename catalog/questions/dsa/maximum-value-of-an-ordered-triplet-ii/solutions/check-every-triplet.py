def maximum_triplet_value(nums: list[int]) -> int:
    best = 0
    n = len(nums)
    for i in range(n):
        for j in range(i + 1, n):
            for k in range(j + 1, n):
                value = (nums[i] - nums[j]) * nums[k]
                best = max(best, value)
    return best
