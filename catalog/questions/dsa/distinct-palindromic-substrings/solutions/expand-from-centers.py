def palindromic_substrings(s: str) -> list[str]:
    found = set()
    n = len(s)
    # An even center number sits on a letter; an odd one sits in the gap between two letters.
    for center in range(2 * n - 1):
        left = center // 2
        right = left + center % 2
        lo, hi = left, right
        while lo >= 0 and hi < n and s[lo] == s[hi]:
            found.add(s[lo:hi + 1])
            lo -= 1
            hi += 1
    return sorted(found)
