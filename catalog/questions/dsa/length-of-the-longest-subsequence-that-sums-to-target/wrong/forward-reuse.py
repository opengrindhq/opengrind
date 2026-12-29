def length_of_longest_subsequence(nums, target):
    best = [-1] * (target + 1)
    best[0] = 0
    for x in nums:
        # Wrong on purpose: counting up lets the same position extend a total it just produced.
        for s in range(x, target + 1):
            rest = s - x
            if best[rest] >= 0:
                best[s] = max(best[s], best[rest] + 1)
    return best[target]
