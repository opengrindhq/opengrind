def my_pow(x: float, n: int) -> float:
    exp = n
    if exp < 0:
        x = 1 / x
        exp = -exp
    result = 1.0
    for used in range(exp):
        result *= x
    return result
