def maximum_jumps(nums: list[int], target: int) -> int:
    n = len(nums)
    # Most jumps from index 0 to each index; -1 marks an index no route reaches.
    jumps = [-1] * n
    jumps[0] = 0
    for j in range(1, n):
        for i in range(j):
            if jumps[i] >= 0 and abs(nums[j] - nums[i]) <= target:
                jumps[j] = max(jumps[j], jumps[i] + 1)
    return jumps[n - 1]
