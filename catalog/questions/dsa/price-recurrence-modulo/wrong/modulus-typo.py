def price_on_day(a: int, b: int, n: int) -> int:
    # Wrong on purpose: the product is reduced with 10**9 instead of 10**9 + 7.
    MOD = 10**9 + 7
    prev, cur = a, b
    for _ in range(3, n + 1):
        product = (prev * cur) % 10**9
        prev, cur = cur, (prev + cur + product) % MOD
    return cur
