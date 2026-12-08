def has_subsequence_with_sum(nums, k):
    # Wrong on purpose: the table is filled upward, so one number can be added to a sum that already used it.
    reachable = [False] * (k + 1)
    reachable[0] = True
    for x in nums:
        for s in range(x, k + 1):
            if reachable[s - x]:
                reachable[s] = True
    return reachable[k]
