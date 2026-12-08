def max_nice_divisors(prime_factors: int) -> int:
    mod = 10**9 + 7
    # Wrong on purpose: a single factor left after the groups of three adds nothing.
    return pow(3, prime_factors // 3, mod) * (2 if prime_factors % 3 == 2 else 1) % mod
