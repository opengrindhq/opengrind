def mod_pow(x: int, n: int, m: int) -> int:
    result = 1 % m
    for _ in range(n):
        result = result * x % m
    return result
