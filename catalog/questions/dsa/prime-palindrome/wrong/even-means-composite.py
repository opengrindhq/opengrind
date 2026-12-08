def prime_palindrome(n: int) -> int:
    # Wrong on purpose: treats every even number as composite, so 2 is never returned.
    m = n
    while True:
        if is_prime(m) and str(m) == str(m)[::-1]:
            return m
        m += 1


def is_prime(x: int) -> bool:
    if x < 2 or x % 2 == 0:
        return False
    d = 3
    while d * d <= x:
        if x % d == 0:
            return False
        d += 2
    return True
