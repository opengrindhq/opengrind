def count_substrings(s: str) -> int:
    n = len(s)
    total = 0
    for i in range(n):
        for j in range(i + 1, n + 1):
            lo, hi = i, j - 1
            while lo < hi and s[lo] == s[hi]:
                lo += 1
                hi -= 1
            if lo >= hi:
                total += 1
    return total
