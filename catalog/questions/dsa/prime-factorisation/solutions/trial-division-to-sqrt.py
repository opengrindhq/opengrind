def prime_factors(n: int) -> list[int]:
    factors = []
    d = 2
    while d * d <= n:
        if n % d == 0:
            factors.append(d)
            while n % d == 0:
                n //= d
        d += 1
    # Whatever is left has no divisor up to its square root, so it is prime.
    if n > 1:
        factors.append(n)
    return factors
