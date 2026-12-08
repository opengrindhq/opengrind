def minimum_mountain_removals(nums: list[int]) -> int:
    n = len(nums)
    up = [1] * n  # the longest strictly rising run that ends at i
    for i in range(n):
        for j in range(i):
            if nums[j] < nums[i]:
                up[i] = max(up[i], up[j] + 1)
    down = [1] * n  # the longest strictly falling run that starts at i
    for i in range(n - 1, -1, -1):
        for j in range(i + 1, n):
            if nums[j] < nums[i]:
                down[i] = max(down[i], down[j] + 1)
    best_kept = 0
    for top in range(1, n - 1):
        if up[top] >= 2 and down[top] >= 2:
            best_kept = max(best_kept, up[top] + down[top] - 1)
    return n - best_kept
