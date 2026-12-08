def is_ugly(n: int) -> bool:
    # Wrong on purpose: each allowed factor is divided out only once, so a repeated factor is left behind.
    if n <= 0:
        return False
    for p in (2, 3, 5):
        if n % p == 0:
            n //= p
    return n == 1
