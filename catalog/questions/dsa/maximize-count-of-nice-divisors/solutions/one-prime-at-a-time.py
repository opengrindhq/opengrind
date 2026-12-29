def max_nice_divisors(prime_factors: int) -> int:
    mod = 10**9 + 7
    left = prime_factors
    count = 1
    total = left  # one prime takes every factor
    while left > 4:
        # This prime gets the power 3. What is left moves on to the next prime.
        power = 3
        count = count * power % mod
        left -= power
        total = count * left % mod
    return total
