def my_pow(x: float, n: int) -> float:
    exp = n
    if exp < 0:
        x = 1 / x
        exp = -exp
    result = 1.0
    while exp > 0:
        if exp & 1:
            result *= x
        x *= x
        exp >>= 1
    return result
