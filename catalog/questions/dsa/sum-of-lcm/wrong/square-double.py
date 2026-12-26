def totient(m: int) -> int:
    result = m
    p = 2
    while p * p <= m:
        if m % p == 0:
            while m % p == 0:
                m //= p
            result -= result // p
        p += 1
    if m > 1:
        result -= result // m
    return result


def coprime_sum(m: int) -> int:
    if m == 1:
        return 1
    return m * totient(m) // 2


def sum_of_lcm(n: int) -> int:
    # Wrong on purpose: when n is a perfect square, the square root's group is added twice.
    total = 0
    d = 1
    while d * d <= n:
        remainder = n % d
        if remainder == 0:
            other = n // d
            d_sum = coprime_sum(d)
            total += d_sum
            other_sum = coprime_sum(other)
            total += other_sum
        d += 1
    return total * n
