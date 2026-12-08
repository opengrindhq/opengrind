def min_flips(s: str) -> int:
    n = len(s)
    best = n
    for r in range(n):
        t = s[r:] + s[:r]
        differ = sum(1 for i, ch in enumerate(t) if ch != str(i % 2))
        best = min(best, differ, n - differ)
    return best
