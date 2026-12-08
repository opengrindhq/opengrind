def count_pairs(n: int) -> int:
    # Wrong on purpose: a prime factor left over after the loop is dropped.
    count = 1
    p = 2
    m = n
    while p * p <= m:
        if m % p == 0:
            e = 0
            while m % p == 0:
                m //= p
                e += 1
            count *= 2 * e + 1
        p += 1
    return count
