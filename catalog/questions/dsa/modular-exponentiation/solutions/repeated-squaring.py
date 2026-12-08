def mod_pow(x: int, n: int, m: int) -> int:
    result = 1 % m
    base = x % m
    while n > 0:
        if n & 1:
            result = result * base % m
        base = base * base % m
        n >>= 1
    return result
