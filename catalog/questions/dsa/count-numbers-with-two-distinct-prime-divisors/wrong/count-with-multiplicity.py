def count_two_prime_divisors(n: int) -> int:
    # Wrong on purpose: counts prime factors with repetition, so 4 and 9 get in.
    total = 0
    for k in range(2, n + 1):
        m, factors, p = k, 0, 2
        while p * p <= m:
            while m % p == 0:
                m //= p
                factors += 1
            p += 1
        if m > 1:
            factors += 1
        if factors == 2:
            total += 1
    return total
