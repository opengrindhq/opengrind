def prime_factors(n: int) -> list[int]:
    # Wrong on purpose: the loop stops at the square root and the value left over is never added.
    factors = []
    d = 2
    while d * d <= n:
        if n % d == 0:
            factors.append(d)
            while n % d == 0:
                n //= d
        d += 1
    return factors
