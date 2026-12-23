def jump(nums: list[int]) -> int:
    n = len(nums)
    # n stands for "not reached yet": no real count of jumps is that large.
    fewest = [0] + [n] * (n - 1)
    for j in range(1, n):
        for i in range(j):
            far = i + nums[i]  # where the longest jump from cell i lands
            if far >= j:
                count = fewest[i] + 1
                fewest[j] = min(fewest[j], count)
    return fewest[n - 1]
