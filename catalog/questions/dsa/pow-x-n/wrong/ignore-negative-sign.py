def my_pow(x: float, n: int) -> float:
    # Wrong on purpose: the exponent's sign is dropped, so the reciprocal is never taken.
    n = abs(n)
    result = 1.0
    while n > 0:
        if n & 1:
            result *= x
        x *= x
        n >>= 1
    return result
