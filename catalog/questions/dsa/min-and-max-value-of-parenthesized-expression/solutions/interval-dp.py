from math import inf


def min_and_max(exp: str) -> list[int]:
    nums = [int(c) for c in exp[::2]]
    ops = exp[1::2]
    n = len(nums)
    low = [[0] * n for _ in range(n)]
    high = [[0] * n for _ in range(n)]
    for d in range(n):
        low[d][d] = high[d][d] = nums[d]
    for size in range(2, n + 1):
        for i in range(n - size + 1):
            j = i + size - 1
            least, greatest = inf, -inf
            for k in range(i, j):
                op = ops[k]
                left_low, left_high = low[i][k], high[i][k]
                right_low, right_high = low[k + 1][j], high[k + 1][j]
                values = [a + b if op == '+' else a * b
                          for a in (left_low, left_high)
                          for b in (right_low, right_high)]
                split_low, split_high = min(values), max(values)
                least = min(least, split_low)
                greatest = max(greatest, split_high)
            low[i][j] = least
            high[i][j] = greatest
    return [low[0][n - 1], high[0][n - 1]]
