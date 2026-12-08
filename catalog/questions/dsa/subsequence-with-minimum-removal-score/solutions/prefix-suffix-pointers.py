def minimum_score(s: str, t: str) -> int:
    n, m = len(s), len(t)

    # pre[a] is the earliest position in s where the first a characters of t can end.
    pre = [-1]
    p = 0
    for a in range(m):
        while p < n and s[p] != t[a]:
            p += 1
        if p == n:
            break
        pre.append(p)
        p += 1

    # suf[b] is the latest position in s where t[b:] can start, or -2 if it cannot fit at all.
    suf = [-2] * (m + 1)
    suf[m] = n
    p = n - 1
    for b in range(m - 1, -1, -1):
        while p >= 0 and s[p] != t[b]:
            p -= 1
        if p < 0:
            break
        suf[b] = p
        p -= 1

    # Keep t[:a] and t[b:], delete t[a:b]. Both a and the smallest valid b only move right.
    best = m
    b = 0
    for a in range(len(pre)):
        b = max(b, a)
        while suf[b] <= pre[a]:
            b += 1
        best = min(best, b - a)
    return best
