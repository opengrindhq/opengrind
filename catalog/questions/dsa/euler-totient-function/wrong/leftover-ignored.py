def totient(n: int) -> int:
    # Wrong on purpose: the prime left over after the loop is never removed.
    result = n
    m = n
    p = 2
    while p * p <= m:
        if m % p == 0:
            while m % p == 0:
                m //= p
            result -= result // p
        p += 1
    return result
