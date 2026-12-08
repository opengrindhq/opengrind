def price_on_day(a: int, b: int, n: int) -> int:
    # Wrong on purpose: the product is kept in a signed 32-bit integer, as in C++ or Java with int.
    MOD = 10**9 + 7
    prev, cur = a, b
    for _ in range(3, n + 1):
        product = (prev * cur) & 0xFFFFFFFF
        if product >= 2**31:
            product -= 2**32
        prev, cur = cur, (prev + cur + product) % MOD
    return cur
