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

    # Keep t[:a] and t[b:], delete t[a:b]. Both a and the smallest valid b only move right.
    best = m
    b = 0
    for a in range(len(pre)):
        end = pre[a]
        b = max(b, a)
        start = suf[b]
        while start <= end:
            b += 1
            start = suf[b]
        gap = b - a
        best = min(best, gap)
    return best
