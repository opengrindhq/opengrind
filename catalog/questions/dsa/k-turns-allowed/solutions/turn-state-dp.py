def count_turn_paths(n: int, m: int, k: int) -> int:
    MOD = 1000000007
    if n == 1 and m == 1:
        return 1
    T = min(k, n + m)
    # right[i][j][t] counts paths reaching (i, j) by a move right with t turns so far. down[i][j][t] is the same for a move down.
    right = [[[0] * (T + 1) for _ in range(m)] for _ in range(n)]
    down = [[[0] * (T + 1) for _ in range(m)] for _ in range(n)]
    if m >= 2:
        right[0][1][0] = 1
    if n >= 2:
        down[1][0][0] = 1
    for i in range(n):
        for j in range(m):
            if i == 0 and j == 0:
                continue
            for t in range(T + 1):
                if j >= 1:
                    right[i][j][t] += right[i][j - 1][t]
                    if t >= 1:
                        right[i][j][t] += down[i][j - 1][t - 1]
                if i >= 1:
                    down[i][j][t] += down[i - 1][j][t]
                    if t >= 1:
                        down[i][j][t] += right[i - 1][j][t - 1]
                right[i][j][t] %= MOD
                down[i][j][t] %= MOD
    total = 0
    for t in range(T + 1):
        total += right[n - 1][m - 1][t] + down[n - 1][m - 1][t]
    return total % MOD
