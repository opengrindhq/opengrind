def kth_factor(n: int, k: int) -> int:
    small = []
    partners = []
    d = 1
    while d * d <= n:
        other = n // d
        remainder = n % d
        if remainder == 0:
            small.append(d)
            if other != d:
                partners.append(other)
        d += 1
    factors = list(small)
    for i in range(len(partners) - 1, -1, -1):
        factors.append(partners[i])
    return factors[k - 1] if k <= len(factors) else -1
