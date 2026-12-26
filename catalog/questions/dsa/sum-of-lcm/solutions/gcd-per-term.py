from math import gcd


def sum_of_lcm(n: int) -> int:
    total = 0
    for i in range(1, n + 1):
        g = gcd(i, n)
        rest = n // g
        multiple = i * rest
        total += multiple
    return total
