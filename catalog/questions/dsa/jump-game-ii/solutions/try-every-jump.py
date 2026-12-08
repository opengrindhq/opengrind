def jump(nums: list[int]) -> int:
    n = len(nums)
    # n stands for "not reached yet": no real count of jumps is that large.
    fewest = [0] + [n] * (n - 1)
    for j in range(1, n):
        for i in range(j):
            if i + nums[i] >= j:
                fewest[j] = min(fewest[j], fewest[i] + 1)
    return fewest[n - 1]
