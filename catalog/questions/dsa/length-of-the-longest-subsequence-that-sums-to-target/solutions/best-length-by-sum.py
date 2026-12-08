def length_of_longest_subsequence(nums, target):
    # best[s] is the most values that add up to s, or -1 when no picks reach s yet.
    best = [-1] * (target + 1)
    best[0] = 0
    for x in nums:
        for s in range(target, x - 1, -1):
            if best[s - x] >= 0:
                best[s] = max(best[s], best[s - x] + 1)
    return best[target]
