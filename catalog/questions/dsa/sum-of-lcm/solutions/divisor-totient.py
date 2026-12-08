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
    # Sum of the numbers from 1 to m that share no factor with m.
    if m == 1:
        return 1
    return m * totient(m) // 2


def sum_of_lcm(n: int) -> int:
    total = 0
    d = 1
    while d * d <= n:
        if n % d == 0:
            total += coprime_sum(d)
            if d * d != n:
                total += coprime_sum(n // d)
        d += 1
    return total * n
