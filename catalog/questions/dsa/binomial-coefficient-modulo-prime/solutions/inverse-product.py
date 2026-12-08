def binomial_mod(n: int, r: int, p: int) -> int:
    k = min(r, n - r)
    top = 1
    bottom = 1
    for i in range(1, k + 1):
        top = top * (n - k + i) % p
        bottom = bottom * i % p
    # p is prime, so bottom^(p-2) is the inverse of bottom modulo p.
    return top * pow(bottom, p - 2, p) % p
