def has_subsequence_with_sum(nums, k):
    # Wrong on purpose: the row is filled from left to right, so a number can be added to a sum that already used it.
    reachable = [False] * (k + 1)
    reachable[0] = True
    for x in nums:
        for s in range(x, k + 1):
            rest = s - x
            if reachable[rest]:
                reachable[s] = True
    return reachable[k]
