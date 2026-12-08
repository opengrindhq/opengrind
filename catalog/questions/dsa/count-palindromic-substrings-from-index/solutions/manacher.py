def count_palindromes_from(s: str, start: int, min_len: int) -> int:
    n = len(s)
    t = ['#'] * (2 * n + 1)
    for k in range(n):
        t[2 * k + 1] = s[k]
    m = len(t)
    p = [0] * m
    c = r = 0
    for i in range(m):
        if i < r:
            p[i] = min(r - i, p[2 * c - i])
        while i - p[i] - 1 >= 0 and i + p[i] + 1 < m and t[i - p[i] - 1] == t[i + p[i] + 1]:
            p[i] += 1
        if i + p[i] > r:
            c, r = i, i + p[i]
    l = start - 1
    count = 0
    for right in range(l + min_len - 1, n):
        if p[l + right + 1] >= right - l + 1:
            count += 1
    return count
