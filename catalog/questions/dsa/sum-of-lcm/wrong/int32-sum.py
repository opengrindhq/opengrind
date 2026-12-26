from math import gcd


def wrap32(x: int) -> int:
    # Keep only the low 32 bits, read as a signed integer, the way a C int behaves.
    x &= 0xFFFFFFFF
    return x - (1 << 32) if x >= (1 << 31) else x


def sum_of_lcm(n: int) -> int:
    # Wrong on purpose: the running total is kept in a 32-bit signed integer.
    total = 0
    for i in range(1, n + 1):
        g = gcd(i, n)
        rest = n // g
        multiple = i * rest
        total = wrap32(total + multiple)
    return total
