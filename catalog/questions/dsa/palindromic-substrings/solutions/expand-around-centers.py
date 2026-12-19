def count_substrings(s: str) -> int:
    n = len(s)
    total = 0
    # Middle 2k is letter k; middle 2k+1 is the gap between letters k and k+1.
    for center in range(2 * n - 1):
        left = center // 2
        right = left + center % 2
        lo, hi = left, right
        found = 0  # palindromes with this middle
        while lo >= 0 and hi < n and s[lo] == s[hi]:
            found += 1
            lo -= 1
            hi += 1
        total += found
    return total
