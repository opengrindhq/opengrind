def count_substrings(s: str) -> int:
    n = len(s)
    total = 0
    for start in range(n):
        for end in range(start, n):
            # Walk in from both ends while the two letters match.
            lo, hi = start, end
            while lo < hi and s[lo] == s[hi]:
                lo += 1
                hi -= 1
            if lo >= hi:
                total += 1
    return total
