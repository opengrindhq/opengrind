def min_flips(s: str) -> int:
    n = len(s)
    best = n
    for r in range(n):
        t = s[r:] + s[:r]
        # differ is the flips to reach 0101...; every other position differs from 1010...
        differ = sum(1 for i, ch in enumerate(t) if ch != str(i % 2))
        other = n - differ
        best = min(best, differ, other)
    return best
