def kth_digit(n: int, m: int, k: int) -> int:
    p = n ** m
    return (p // 10 ** (k - 1)) % 10
