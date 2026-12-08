def lcs_of_three(a: str, b: str, c: str) -> int:
    n, m, k = len(a), len(b), len(c)
    prev = [[0] * (k + 1) for _ in range(m + 1)]
    for i in range(1, n + 1):
        cur = [[0] * (k + 1) for _ in range(m + 1)]
        for j in range(1, m + 1):
            for t in range(1, k + 1):
                if a[i - 1] == b[j - 1] == c[t - 1]:
                    cur[j][t] = prev[j - 1][t - 1] + 1
                else:
                    cur[j][t] = max(prev[j][t], cur[j - 1][t], cur[j][t - 1])
        prev = cur
    return prev[m][k]
