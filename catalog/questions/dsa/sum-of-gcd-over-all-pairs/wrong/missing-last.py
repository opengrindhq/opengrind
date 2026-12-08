from math import gcd

def sum_gcd(n: int) -> int:
    # Wrong on purpose: the outer loop stops one short, so pairs ending at n are skipped.
    total = 0
    for j in range(2, n):
        for i in range(1, j):
            total += gcd(i, j)
    return total
