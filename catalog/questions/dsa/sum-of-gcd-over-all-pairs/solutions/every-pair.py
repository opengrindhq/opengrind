from math import gcd

def sum_gcd(n: int) -> int:
    total = 0
    for i in range(1, n + 1):
        for j in range(i + 1, n + 1):
            g = gcd(i, j)
            total += g
    return total
