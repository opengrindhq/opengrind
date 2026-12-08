def count_substrings(s: str) -> int:
    # Wrong on purpose: grows only from single letters, so even-length palindromes such as bb are missed.
    total = 0
    for center in range(len(s)):
        lo, hi = center, center
        while lo >= 0 and hi < len(s) and s[lo] == s[hi]:
            total += 1
            lo -= 1
            hi += 1
    return total
