def palindromic_substrings(s: str) -> list[str]:
    found = set()
    n = len(s)
    # Even centers (odd center index) sit between two letters; odd centers sit on a letter.
    for center in range(2 * n - 1):
        left = center // 2
        right = left + center % 2
        while left >= 0 and right < n and s[left] == s[right]:
            found.add(s[left:right + 1])
            left -= 1
            right += 1
    return sorted(found)
