def minimum_mountain_removals(nums: list[int]) -> int:
    n = len(nums)
    up = [1] * n  # the longest strictly rising run that ends at each position
    for end in range(n):
        for j in range(end):
            if nums[j] < nums[end]:
                up[end] = max(up[end], up[j] + 1)
    down = [1] * n  # the longest strictly falling run that starts at each position
    for start in range(n - 1, -1, -1):
        for j in range(start + 1, n):
            if nums[j] < nums[start]:
                down[start] = max(down[start], down[j] + 1)
    kept = [0] * n  # the size of the largest mountain with its top at each position, 0 for none
    best_kept = 0
    for top in range(1, n - 1):
        if up[top] >= 2 and down[top] >= 2:
            kept[top] = up[top] + down[top] - 1  # the top is counted on both sides
            best_kept = max(best_kept, kept[top])
    return n - best_kept
