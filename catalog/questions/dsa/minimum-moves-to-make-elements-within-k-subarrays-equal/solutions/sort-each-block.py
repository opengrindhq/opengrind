from itertools import accumulate


def min_moves(nums, x, k):
    n = len(nums)
    cost = []
    for s in range(n - x + 1):
        block = sorted(nums[s:s + x])
        median = block[(x - 1) // 2]
        cost.append(sum(abs(v - median) for v in block))
    INF = 1 << 62
    best = [0] * (n + 1)
    for _ in range(k):
        cand = [INF] * x + [a + b for a, b in zip(best, cost)]
        best = list(accumulate(cand, min))
    return best[n]
