def max_nice_divisors(prime_factors: int) -> int:
    mod = 10**9 + 7
    k = prime_factors
    if k <= 3:
        return k
    if k % 3 == 0:
        return pow(3, k // 3, mod)
    if k % 3 == 1:
        # One left over: two twos (4) beat a three and a one (3).
        return 4 * pow(3, (k - 4) // 3, mod) % mod
    return 2 * pow(3, k // 3, mod) % mod
