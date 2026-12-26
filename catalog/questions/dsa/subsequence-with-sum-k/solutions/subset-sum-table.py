def has_subsequence_with_sum(nums, k):
    reachable = [False] * (k + 1)
    reachable[0] = True
    for x in nums:
        # Go down from k, so each number is used at most once.
        for s in range(k, x - 1, -1):
            rest = s - x
            if reachable[rest]:
                reachable[s] = True
    return reachable[k]
