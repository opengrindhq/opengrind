def largest_palindrome(n):
    lo = 10 ** (n - 1)
    hi = 10 ** n - 1
    best = 0
    for a in range(lo, hi + 1):
        for b in range(a, hi + 1):
            p = a * b
            s = str(p)
            if s == s[::-1] and p > best:
                best = p
    return best % 1337
