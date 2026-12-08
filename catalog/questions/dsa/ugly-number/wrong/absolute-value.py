def is_ugly(n: int) -> bool:
    # Wrong on purpose: the sign is dropped, so a negative number is judged by its size.
    n = abs(n)
    if n == 0:
        return False
    for p in (2, 3, 5):
        while n % p == 0:
            n //= p
    return n == 1
