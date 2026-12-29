def palindromic_substrings(s: str) -> list[str]:
    found = set()
    n = len(s)
    for start in range(n):
        for end in range(start, n):
            piece = s[start:end + 1]
            lo, hi = start, end
            while lo < hi and s[lo] == s[hi]:
                lo += 1
                hi -= 1
            if lo >= hi:
                found.add(piece)
    return sorted(found)
