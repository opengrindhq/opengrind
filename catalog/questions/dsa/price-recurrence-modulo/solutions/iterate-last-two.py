def price_on_day(a: int, b: int, n: int) -> int:
    MOD = 10**9 + 7
    prev, cur = a, b
    for _ in range(3, n + 1):
        prev, cur = cur, (prev + cur + prev * cur) % MOD
    return cur
