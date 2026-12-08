def palindromic_substrings(s: str) -> list[str]:
    # Wrong on purpose: only odd-length palindromes are ever tried.
    found = set()
    n = len(s)
    for mid in range(n):
        left, right = mid, mid
        while left >= 0 and right < n and s[left] == s[right]:
            found.add(s[left:right + 1])
            left -= 1
            right += 1
    return sorted(found)
