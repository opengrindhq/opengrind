from itertools import accumulate


def min_moves(nums, x, k):
    # Wrong on purpose: each block is levelled at its rounded-down average instead of its median.
    n = len(nums)
    cost = []
    for start in range(n - x + 1):
        block = nums[start:start + x]
        target = sum(block) // x
        gaps = [abs(v - target) for v in block]
        cost.append(sum(gaps))
    INF = 1 << 62
    best = [0] * (n + 1)
    for _ in range(k):
        cand = [INF] * x + [a + b for a, b in zip(best, cost)]
        best = list(accumulate(cand, min))
    return best[n]
