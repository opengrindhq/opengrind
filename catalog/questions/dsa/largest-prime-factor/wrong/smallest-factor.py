def largest_prime_factor(n: int) -> int:
    # Wrong on purpose: returns the smallest prime factor.
    if n == 1:
        return -1
    d = 2
    while d * d <= n:
        if n % d == 0:
            return d
        d += 1
    return n
