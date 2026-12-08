def kth_factor(n: int, k: int) -> int:
    small = []
    partners = []
    d = 1
    while d * d <= n:
        if n % d == 0:
            small.append(d)
            if d != n // d:
                partners.append(n // d)
        d += 1
    factors = small + partners[::-1]
    return factors[k - 1] if k <= len(factors) else -1
