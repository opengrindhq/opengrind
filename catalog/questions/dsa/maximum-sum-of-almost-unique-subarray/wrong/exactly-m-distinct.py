def max_sum(nums, m, k):
    counts = {}
    window = 0
    best = 0
    for i, x in enumerate(nums):
        counts[x] = counts.get(x, 0) + 1
        window += x
        if i >= k:
            y = nums[i - k]
            window -= y
            counts[y] -= 1
            if counts[y] == 0:
                del counts[y]
        # Wrong on purpose: a window with more than m different values is still almost unique.
        if i >= k - 1 and len(counts) == m:
            best = max(best, window)
    return best
