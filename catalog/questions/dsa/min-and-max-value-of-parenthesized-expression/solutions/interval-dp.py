def min_and_max(exp: str) -> list[int]:
    nums = [int(c) for c in exp[::2]]
    ops = exp[1::2]
    n = len(nums)
    low = [[0] * n for _ in range(n)]
    high = [[0] * n for _ in range(n)]
    for i in range(n):
        low[i][i] = high[i][i] = nums[i]
    for length in range(2, n + 1):
        for i in range(n - length + 1):
            j = i + length - 1
            results = []
            for k in range(i, j):
                for a in (low[i][k], high[i][k]):
                    for b in (low[k + 1][j], high[k + 1][j]):
                        results.append(a + b if ops[k] == '+' else a * b)
            low[i][j] = min(results)
            high[i][j] = max(results)
    return [low[0][n - 1], high[0][n - 1]]
