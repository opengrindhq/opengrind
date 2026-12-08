def shortest_palindrome(s):
    n = len(s)
    for k in range(n, -1, -1):
        lo, hi = 0, k - 1
        while lo < hi and s[lo] == s[hi]:
            lo += 1
            hi -= 1
        if lo >= hi:
            return s[k:][::-1] + s
    return s
