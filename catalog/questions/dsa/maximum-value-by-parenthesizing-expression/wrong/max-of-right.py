def max_value(expression: str) -> int:
    # Wrong on purpose: when subtracting, the largest value of the right side is used, not the smallest.
    nums = [int(c) for c in expression[0::2]]
    ops = expression[1::2]
    n = len(nums)
    lo = [[0] * n for _ in range(n)]
    hi = [[0] * n for _ in range(n)]
    for i in range(n):
        lo[i][i] = hi[i][i] = nums[i]
    for length in range(2, n + 1):
        for i in range(n - length + 1):
            j = i + length - 1
            low, high = None, None
            for k in range(i, j):
                a_lo, a_hi = lo[i][k], hi[i][k]
                b_lo, b_hi = lo[k + 1][j], hi[k + 1][j]
                op = ops[k]
                if op == '+':
                    cands = [a_lo + b_lo, a_hi + b_hi]
                elif op == '-':
                    cands = [a_lo - b_hi, a_hi - b_hi]
                else:
                    cands = [a_lo * b_lo, a_lo * b_hi, a_hi * b_lo, a_hi * b_hi]
                for v in cands:
                    low = v if low is None else min(low, v)
                    high = v if high is None else max(high, v)
            lo[i][j] = low
            hi[i][j] = high
    return hi[0][n - 1]
