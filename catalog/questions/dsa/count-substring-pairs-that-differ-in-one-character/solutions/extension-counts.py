def count_substrings(s: str, t: str) -> int:
    n, m = len(s), len(t)
    # before[i][j]: how many letters match directly left of s[i] and t[j].
    before = [[0] * (m + 1) for _ in range(n + 1)]
    for i in range(1, n + 1):
        for j in range(1, m + 1):
            if s[i - 1] == t[j - 1]:
                before[i][j] = before[i - 1][j - 1] + 1
    # after[i][j]: how many letters match starting at s[i] and t[j].
    after = [[0] * (m + 1) for _ in range(n + 1)]
    for i in range(n - 1, -1, -1):
        for j in range(m - 1, -1, -1):
            if s[i] == t[j]:
                after[i][j] = after[i + 1][j + 1] + 1
    total = 0
    for i in range(n):
        for j in range(m):
            if s[i] != t[j]:
                total += (before[i][j] + 1) * (after[i + 1][j + 1] + 1)
    return total
