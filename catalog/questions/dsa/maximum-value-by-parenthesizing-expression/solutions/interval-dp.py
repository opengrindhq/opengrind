from math import inf


def max_value(expression: str) -> int:
    nums = [int(c) for c in expression[0::2]]
    ops = expression[1::2]
    n = len(nums)
    lo = [[0] * n for _ in range(n)]
    hi = [[0] * n for _ in range(n)]
    for d in range(n):
        lo[d][d] = hi[d][d] = nums[d]
    for size in range(2, n + 1):
        for i in range(n - size + 1):
            j = i + size - 1
            low, high = inf, -inf
            for k in range(i, j):
                a_lo, a_hi = lo[i][k], hi[i][k]
                b_lo, b_hi = lo[k + 1][j], hi[k + 1][j]
                op = ops[k]
                if op == '+':
                    least, most = a_lo + b_lo, a_hi + b_hi
                elif op == '-':
                    least, most = a_lo - b_hi, a_hi - b_lo
                else:
                    products = [a_lo * b_lo, a_lo * b_hi, a_hi * b_lo, a_hi * b_hi]
                    least, most = min(products), max(products)
                low = min(low, least)
                high = max(high, most)
            lo[i][j] = low
            hi[i][j] = high
    return hi[0][n - 1]
