def is_match(s: str, p: str) -> bool:
    m, n = len(s), len(p)
    # ok[i][j]: does s from i onward match p from j onward?
    ok = [[False] * (n + 1) for _ in range(m + 1)]
    ok[m][n] = True
    for i in range(m, -1, -1):
        for j in range(n - 1, -1, -1):
            first = i < m and p[j] in (s[i], '.')
            if j + 1 < n and p[j + 1] == '*':
                skip = ok[i][j + 2]  # zero copies
                take = not skip and first and ok[i + 1][j]  # one more copy, same star
                matches = skip or take
            else:
                matches = first and ok[i + 1][j + 1]
            ok[i][j] = matches
    return ok[0][0]
