def count_pairs(n: int) -> int:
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
    if m > 1:
        # One prime is left over, with exponent 1: 3 choices.
        count *= 3
    return count
