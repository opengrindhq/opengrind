# Wrong on purpose: stops one short of the root, so squares of primes slip through.
def is_prime(n: int) -> bool:
    if n < 2:
        return False
    d = 2
    while d * d < n:
        partner = n // d
        remainder = n - d * partner
        if remainder == 0:
            return False
        d += 1
    return True
