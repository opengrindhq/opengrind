def kth_factor(n: int, k: int) -> int:
    # Wrong on purpose: when a divisor is the square root of n, it is listed twice.
    small, partners = [], []
    d = 1
    while d * d <= n:
        if n % d == 0:
            small.append(d)
            partners.append(n // d)
        d += 1
    factors = small + partners[::-1]
    return factors[k - 1] if k <= len(factors) else -1
