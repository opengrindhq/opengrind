def largest_prime_factor(n: int) -> int:
    # Wrong on purpose: only searches for divisors up to the square root of the original n.
    best = -1
    d = 2
    while d * d <= n:
        if n % d == 0:
            best = d
        d += 1
    return best
