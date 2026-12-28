def totient(n: int) -> int:
    # result: the numbers still standing. m: what is left of n to split into primes.
    result, m, p = n, n, 2
    while p * p <= m:
        if m % p == 0:
            while m % p == 0:
                m //= p
            removed = result // p
            result -= removed
        p += 1
    if m > 1:
        removed = result // m
        result -= removed
    return result
