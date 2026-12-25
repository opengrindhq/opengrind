def is_prime(n: int) -> bool:
    if n < 2:
        return False
    d = 2
    while d * d <= n:
        partner = n // d
        remainder = n - d * partner  # the same as n % d
        if remainder == 0:
            return False
        d += 1
    return True
