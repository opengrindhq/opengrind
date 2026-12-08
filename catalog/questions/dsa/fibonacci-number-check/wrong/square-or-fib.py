import math


def is_fibonacci(n: int) -> bool:
    # Wrong on purpose: any perfect square is counted as Fibonacci too.
    r = math.isqrt(n)
    if r * r == n:
        return True
    a, b = 0, 1
    while a < n:
        a, b = b, a + b
    return a == n
