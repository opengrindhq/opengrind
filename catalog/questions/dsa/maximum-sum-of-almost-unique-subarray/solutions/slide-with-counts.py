def max_sum(nums, m, k):
    # counts holds how many times each value is in the window; its size is the number of distinct values.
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
        if i >= k - 1 and len(counts) >= m:
            best = max(best, window)
    return best
