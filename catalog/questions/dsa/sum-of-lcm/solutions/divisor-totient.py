def totient(m: int) -> int:
    # How many numbers from 1 to m share no factor above 1 with m.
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
    # The group sum of m: the numbers from 1 to m that share no factor above 1 with m, added up.
    if m == 1:
        return 1
    return m * totient(m) // 2


def sum_of_lcm(n: int) -> int:
    total = 0
    d = 1
    while d * d <= n:
        remainder = n % d
        if remainder == 0:
            # d divides n, and so does its partner n // d. Add the group sum of each.
            other = n // d
            d_sum = coprime_sum(d)
            total += d_sum
            if d * d != n:
                other_sum = coprime_sum(other)
                total += other_sum
        d += 1
    return total * n
