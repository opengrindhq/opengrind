def largest_palindrome(n):
    # Wrong on purpose: stops at the first palindrome the row-by-row walk meets.
    hi = 10 ** n - 1
    lo = 10 ** (n - 1)
    for a in range(hi, lo - 1, -1):
        for b in range(hi, a - 1, -1):
            p = a * b
            s = str(p)
            if s == s[::-1]:
                return p % 1337
    return 0
