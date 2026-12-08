def my_pow(x: float, n: int) -> float:
    # Wrong on purpose: the exponent is negated in 32 bits, as in C, C++ or Java. Negating the smallest
    # 32-bit integer overflows and stays negative, so the loop below never runs.
    if n < 0:
        x = 1 / x
        n = (-n + 2**31) % 2**32 - 2**31
    result = 1.0
    while n > 0:
        if n & 1:
            result *= x
        x *= x
        n >>= 1
    return result
