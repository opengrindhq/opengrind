def is_ugly(n: int) -> bool:
    if n <= 0:
        return False
    d = 2
    while d * d <= n:
        while n % d == 0:
            if d not in (2, 3, 5):
                return False
            n //= d
        d += 1
    # What is left is one, or a prime above the square root, which is only allowed when it is 2, 3 or 5.
    return n in (1, 2, 3, 5)
