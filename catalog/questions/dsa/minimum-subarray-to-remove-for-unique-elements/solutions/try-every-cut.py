def min_removal(nums: list[int]) -> int:
    n = len(nums)
    best = n
    for p in range(n + 1):  # the front that stays is the first p values
        j = p  # the back that stays starts at j
        # Move j right until the values that stay are all different.
        while j <= n and len(set(nums[:p] + nums[j:])) < p + n - j:
            j += 1
        if j <= n:
            removed = j - p
            best = min(best, removed)
    return best
