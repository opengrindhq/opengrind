def is_long_pressed_name(name: str, typed: str) -> bool:
    n, m = len(name), len(typed)
    # ok[i][j]: the first i name letters can give the first j typed letters.
    ok = [[False] * (m + 1) for _ in range(n + 1)]
    ok[0][0] = True
    for i in range(1, n + 1):
        for j in range(1, m + 1):
            if name[i - 1] == typed[j - 1]:
                ok[i][j] = ok[i - 1][j - 1] or ok[i][j - 1]
    return ok[n][m]
