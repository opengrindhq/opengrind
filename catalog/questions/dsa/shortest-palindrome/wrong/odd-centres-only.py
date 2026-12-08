def shortest_palindrome(s):
    # Wrong on purpose: only odd-length palindromes, centred on a letter, are ever found.
    n = len(s)
    best = 0
    for centre in range(n):
        lo = hi = centre
        while lo >= 0 and hi < n and s[lo] == s[hi]:
            if lo == 0:
                best = max(best, hi + 1)
            lo -= 1
            hi += 1
    return s[best:][::-1] + s
