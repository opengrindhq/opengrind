def find_permutation(nums):
    n = len(nums)
    full = (1 << n) - 1
    INF = float("inf")
    # step[j][k]: what it costs to go from j to k.
    step = [[abs(j - nums[k]) for k in range(n)] for j in range(n)]
    # best[placed][j]: the cheapest way to finish the loop once the set `placed` is used and j was placed last.
    best = [[INF] * n for _ in range(1 << n)]
    for j in range(n):
        best[full][j] = step[j][0]
    # Every set holds 0, the start, so every set is an odd number.
    for placed in range(full - 2, 0, -2):
        for j in range(n):
            if not (placed >> j) & 1:
                continue
            cheapest = INF
            for k in range(n):
                if not (placed >> k) & 1:
                    cost = step[j][k] + best[placed | (1 << k)][k]
                    if cost < cheapest:
                        cheapest = cost
            best[placed][j] = cheapest
    # Walk from the start. The first k that keeps the cost is the smallest, so equal loops give the first in order.
    perm, used, cur = [0], 1, 0
    while used != full:
        for k in range(n):
            if not (used >> k) & 1 and step[cur][k] + best[used | (1 << k)][k] == best[used][cur]:
                perm.append(k)
                used |= 1 << k
                cur = k
                break
    return perm
