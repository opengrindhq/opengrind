import math


def count_triples(n):
    count = 0
    for a in range(1, n + 1):
        for b in range(1, n + 1):
            total = a * a + b * b
            c = math.isqrt(total)
            if c <= n and c * c == total:
                count += 1
    return count
