def find_permutation(nums):
    n = len(nums)
    full = (1 << n) - 1
    INF = float("inf")
    # best[placed][j]: the cheapest cost to finish the loop when the set `placed` is used and j was placed last.
    best = [[INF] * n for _ in range(1 << n)]
    for j in range(n):
        best[full][j] = abs(j - nums[0])
    for placed in range(full - 1, 0, -1):
        if not placed & 1:
            continue
        for j in range(n):
            if not (placed >> j) & 1:
                continue
            cheapest = INF
            for k in range(n):
                if not (placed >> k) & 1:
                    cost = abs(j - nums[k]) + best[placed | (1 << k)][k]
                    if cost < cheapest:
                        cheapest = cost
            best[placed][j] = cheapest
    perm, placed, cur = [0], 1, 0
    while placed != full:
        for k in range(n):
            if not (placed >> k) & 1 and abs(cur - nums[k]) + best[placed | (1 << k)][k] == best[placed][cur]:
                perm.append(k)
                placed |= 1 << k
                cur = k
                break
    return perm
