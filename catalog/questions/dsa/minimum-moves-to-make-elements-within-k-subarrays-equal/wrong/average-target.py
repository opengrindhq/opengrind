from itertools import accumulate


def min_moves(nums, x, k):
    # Wrong on purpose: each block is levelled at its rounded-down average instead of its median.
    n = len(nums)
    cost = []
    for s in range(n - x + 1):
        block = nums[s:s + x]
        target = sum(block) // x
        cost.append(sum(abs(v - target) for v in block))
    INF = 1 << 62
    best = [0] * (n + 1)
    for _ in range(k):
        cand = [INF] * x + [a + b for a, b in zip(best, cost)]
        best = list(accumulate(cand, min))
    return best[n]
