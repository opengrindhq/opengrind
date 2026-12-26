import math


def non_special_count(l: int, r: int) -> int:
    special = 0
    for x in range(l, r + 1):
        # Count all divisors of x, pairing each small divisor d with its partner x // d.
        divisors = 0
        for d in range(1, math.isqrt(x) + 1):
            if x % d == 0:
                partner = x // d
                divisors += 1 if d == partner else 2
        # Proper divisors leave out x itself, so x is special when it has exactly three divisors in all.
        if divisors == 3:
            special += 1
    return (r - l + 1) - special
