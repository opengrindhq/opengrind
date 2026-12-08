def count_substrings(s: str) -> int:
    n = len(s)
    total = 0
    # Center 2k is letter k; center 2k+1 is the gap between letters k and k+1.
    for center in range(2 * n - 1):
        lo = center // 2
        hi = lo + center % 2
        while lo >= 0 and hi < n and s[lo] == s[hi]:
            total += 1
            lo -= 1
            hi += 1
    return total
