def mod_pow(x: int, n: int, m: int) -> int:
    result = 1 % m
    for used in range(n):
        product = result * x
        result = product % m
    return result
