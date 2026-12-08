def get_factors(n):
    # Wrong on purpose: only pairs of factors, never a product of three or more.
    return [[f, n // f] for f in range(2, int(n ** 0.5) + 1) if n % f == 0]
