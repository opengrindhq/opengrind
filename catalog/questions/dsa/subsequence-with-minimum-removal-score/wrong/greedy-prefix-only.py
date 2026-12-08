def minimum_score(s: str, t: str) -> int:
    # Wrong on purpose: keep the longest prefix of t that matches greedily, and delete everything after it,
    # without checking whether some later part of t could be kept.
    n, m = len(s), len(t)
    p = 0
    kept = 0
    for a in range(m):
        while p < n and s[p] != t[a]:
            p += 1
        if p == n:
            break
        kept += 1
        p += 1
    if kept == m:
        return 0
    return m - kept
