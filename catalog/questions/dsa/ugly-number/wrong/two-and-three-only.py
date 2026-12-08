def is_ugly(n: int) -> bool:
    # Wrong on purpose: five is never divided out, so a number with a factor of five is rejected.
    if n <= 0:
        return False
    for p in (2, 3):
        while n % p == 0:
            n //= p
    return n == 1
