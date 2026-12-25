def count_pairs(n: int) -> int:
    # Wrong on purpose: the loop stops when p * p equals what is left, so that square is counted as one prime.
    count = 1
    p = 2
    m = n
    while p * p < m:
        if m % p == 0:
            e = 0
            while m % p == 0:
                m //= p
                e += 1
            count *= 2 * e + 1
        p += 1
    if m > 1:
        count *= 3
    return count
