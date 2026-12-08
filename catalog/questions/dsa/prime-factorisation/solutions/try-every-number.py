def prime_factors(n: int) -> list[int]:
    factors = []
    rest = n
    for d in range(2, n + 1):
        if rest % d == 0:
            factors.append(d)
            while rest % d == 0:
                rest //= d
        if rest == 1:
            break
    return factors
