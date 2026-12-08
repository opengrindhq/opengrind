import math


def largest_palindrome(n):
    if n == 1:
        return 9  # one-digit factors give products up to 81, and 9 is the largest palindrome among them
    hi = 10 ** n - 1
    lo = 10 ** (n - 1)
    for half in range(hi, lo - 1, -1):
        s = str(half)
        p = int(s + s[::-1])
        # The larger factor is at least the square root, and no factor can exceed hi.
        low = max(math.isqrt(p), -(-p // hi))
        for d in range(hi, low - 1, -1):
            if p % d == 0:
                return p % 1337
