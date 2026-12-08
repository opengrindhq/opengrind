def has_subsequence_with_sum(nums, k):
    reachable = [False] * (k + 1)
    reachable[0] = True
    for x in nums:
        for s in range(k, x - 1, -1):
            if reachable[s - x]:
                reachable[s] = True
    return reachable[k]
