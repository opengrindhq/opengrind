from math import gcd


def count_gcd_pairs(low: int, high: int, g: int) -> int:
    total = 0
    for x in range(low, high + 1):
        for y in range(low, high + 1):
            divisor = gcd(x, y)
            if divisor == g:
                total += 1
    return total
