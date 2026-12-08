def minimum_score(s: str, t: str) -> int:
    n, m = len(s), len(t)

    pre = [-1]
    p = 0
    for a in range(m):
        while p < n and s[p] != t[a]:
            p += 1
        if p == n:
            break
        pre.append(p)
        p += 1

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

    # For each kept prefix, try every possible start of the kept suffix from the left, until one fits.
    best = m
    for a in range(len(pre)):
        for b in range(a, m + 1):
            if suf[b] > pre[a]:
                best = min(best, b - a)
                break
    return best
