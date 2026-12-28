def minimum_score(s: str, t: str) -> int:
    n, m = len(s), len(t)

    # pre[a] is the earliest position in s where the first a characters of t can end.
    pre = [-1]
    p = 0
    for i in range(m):
        while p < n and s[p] != t[i]:
            p += 1
        if p == n:
            break
        pre.append(p)
        p += 1

    # suf[b] is the latest position in s where t[b:] can start, or -2 if it cannot fit at all.
    suf = [-2] * (m + 1)
    suf[m] = n
    q = n - 1
    for j in range(m - 1, -1, -1):
        while q >= 0 and s[q] != t[j]:
            q -= 1
        if q < 0:
            break
        suf[j] = q
        q -= 1

    # For each kept prefix, try every possible start of the kept suffix from the left, until one fits.
    best = m
    for a in range(len(pre)):
        end = pre[a]
        for b in range(a, m + 1):
            start = suf[b]
            if start > end:
                gap = b - a
                best = min(best, gap)
                break
    return best
