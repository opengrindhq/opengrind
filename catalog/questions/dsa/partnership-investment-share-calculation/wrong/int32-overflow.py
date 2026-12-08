def wrap32(v):
    v &= 0xFFFFFFFF
    return v - 0x100000000 if v >= 0x80000000 else v


def third_investment(a: int, b: int, total_profit: int, c_share: int) -> int:
    # Wrong on purpose: the product is computed in 32-bit int, so large values wrap around.
    numerator = wrap32(2 * c_share * (a + b))
    return numerator // (total_profit - c_share)
