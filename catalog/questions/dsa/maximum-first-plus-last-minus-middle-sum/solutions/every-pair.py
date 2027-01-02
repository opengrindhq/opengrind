def best_ends_minus_middle(nums: list[int]) -> int:
    best = max(nums)  # one element alone
    n = len(nums)
    for i in range(n):
        middle = 0
        for j in range(i + 1, n):
            value = nums[i] + nums[j] - middle
            best = max(best, value)
            middle += nums[j]  # only after scoring: nums[j] is in the middle for the next end
    return best
