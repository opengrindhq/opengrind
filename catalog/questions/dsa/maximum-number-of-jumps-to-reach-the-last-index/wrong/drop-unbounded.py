def maximum_jumps(nums: list[int], target: int) -> int:
    # Wrong on purpose: checks only the rise to the next value, so any drop is allowed.
    n = len(nums)
    jumps = [-1] * n
    jumps[0] = 0
    for j in range(1, n):
        for i in range(j):
            if jumps[i] >= 0 and nums[j] - nums[i] <= target:
                jumps[j] = max(jumps[j], jumps[i] + 1)
    return jumps[n - 1]
